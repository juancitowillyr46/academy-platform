// HU-01.13 (ADR 0034): the invitation page. No framework and no build.
// Rules (architecture tests): the session lives only in this module's memory (no browser storage, no cookies),
// and every value from the API is written with textContent.

const TESTED_COLORS = ["#1D4ED8", "#1E6B45", "#0E7490", "#6D28D9"];
const ROLES = { OWNER: "Dueño", ADMIN: "Administrador", STAFF: "Personal", VIEWER: "Solo consulta" };
const MESSAGES = {
  INVITATION_EXPIRED: ["Esta invitación ya no es válida", "Pide una nueva a tu academia."],
  TENANT_SUSPENDED: ["Esta academia no está disponible", "Habla con tu academia."],
  MEMBER_DISABLED: ["Tu acceso está deshabilitado", "Tu acceso a esta academia está deshabilitado. Habla con tu academia."],
  NOT_CONFIGURED: ["La página no está lista", "Falta la configuración de la invitación. Avísale a tu academia."],
  NETWORK: ["No pudimos conectarnos", "Revisa tu conexión y vuelve a abrir el enlace."],
  UNKNOWN: ["Algo salió mal", "Vuelve a abrir el enlace en un momento."],
};
const BAD_CREDENTIALS = "Correo o clave incorrectos.";
const PHONE = /^\+[0-9]{8,15}$/;

const token = decodeURIComponent(location.pathname.split("/").filter(Boolean)[1] ?? "");
let config = null;
let invitation = null;
let accessToken = null; // Only here, only until the invitation is accepted.

const $ = (selector) => document.querySelector(selector);
const $$ = (selector) => document.querySelectorAll(selector);

function show(id) {
  for (const section of $$("main > section")) {
    section.hidden = section.id !== id;
  }
  window.scrollTo(0, 0);
}

function showProblem(code) {
  const [title, text] = MESSAGES[code] ?? MESSAGES.UNKNOWN;
  $("#problem-title").textContent = title;
  $("#problem-text").textContent = text;
  show("problem");
}

class ApiError extends Error {
  constructor(status, code, errors) {
    super(code);
    this.status = status;
    this.code = code;
    this.errors = errors ?? {};
  }
}

async function request(url, options = {}) {
  let response;
  try {
    response = await fetch(url, { ...options, credentials: "omit", cache: "no-store", referrerPolicy: "no-referrer" });
  } catch {
    throw new ApiError(0, "NETWORK");
  }
  const body = await response.json().catch(() => null);
  if (!response.ok) {
    // API: Problem Details with `code`; Supabase Auth: `error_code` / `error`.
    const code = body?.code ?? body?.error_code ?? body?.error ?? "UNKNOWN";
    throw new ApiError(response.status, code, body?.errors);
  }
  return body;
}

const json = (data) => ({ method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify(data) });
const invitationUrl = (suffix = "") => `/api/v1/invitations/${encodeURIComponent(token)}${suffix}`;

async function signIn(password) {
  const session = await request(`${config.supabaseUrl}/auth/v1/token?grant_type=password`, {
    ...json({ email: invitation.email, password }),
    headers: { "Content-Type": "application/json", apikey: config.publicKey },
  });
  accessToken = session.access_token;
}

async function signOut() {
  const current = accessToken;
  accessToken = null;
  if (!current) return;
  try {
    await fetch(`${config.supabaseUrl}/auth/v1/logout`, {
      method: "POST",
      headers: { apikey: config.publicKey, Authorization: `Bearer ${current}` },
      credentials: "omit",
      referrerPolicy: "no-referrer",
    });
  } catch {
    // The access token is already forgotten; it expires on its own.
  }
}

async function accept() {
  try {
    await request(invitationUrl("/accept"), { method: "POST", headers: { Authorization: `Bearer ${accessToken}` } });
    return "ACCEPTED";
  } catch (error) {
    if (error.code === "ALREADY_MEMBER") return "ALREADY_MEMBER";
    throw error;
  } finally {
    await signOut();
  }
}

function showDone(result) {
  const academy = invitation.academyName;
  $("#done-title").textContent =
    result === "ALREADY_MEMBER" ? `Ya eres parte de ${academy}` : `Listo, ya eres parte de ${academy}`;
  $("#done-text").textContent = invitation.hasAccount
    ? "Abre PlayerTech y entra con tu correo y tu clave."
    : "Ahora instala PlayerTech en este celular y entra con tu correo y tu clave.";
  $("[data-email-text]").textContent = invitation.email;

  const agent = navigator.userAgent;
  const isIos = /iPhone|iPad|iPod/.test(agent) || (/Macintosh/.test(agent) && navigator.maxTouchPoints > 1);
  const url = isIos ? config.iosInstallUrl : /Android/.test(agent) ? config.androidInstallUrl : null;
  const install = $("#install");
  if (url) {
    install.href = url;
    install.rel = "noopener noreferrer";
    install.hidden = false;
  }
  $("#no-install").hidden = Boolean(url);
  show("done");
}

function clearErrors(form) {
  for (const field of form.querySelectorAll(".field")) field.classList.remove("invalid");
  for (const error of form.querySelectorAll("[data-error-for], [data-form-error]")) {
    error.textContent = "";
    error.hidden = true;
  }
}

function setFieldError(form, name, message) {
  const error = form.querySelector(`[data-error-for="${name}"]`);
  if (!error) return false;
  error.textContent = message;
  error.hidden = false;
  error.closest(".field").classList.add("invalid");
  return true;
}

function setFormError(form, message) {
  const error = form.querySelector("[data-form-error]");
  error.textContent = message;
  error.hidden = false;
}

// Shows an error of a submit: on its field, on the form, or on the whole page when the invitation is no longer usable.
function handleSubmitError(form, error) {
  if (["INVITATION_EXPIRED", "TENANT_SUSPENDED", "MEMBER_DISABLED"].includes(error.code)) {
    showProblem(error.code);
  } else if (error.code === "invalid_credentials" || error.code === "invalid_grant") {
    setFieldError(form, "password", BAD_CREDENTIALS) || setFormError(form, BAD_CREDENTIALS);
  } else if (error.code === "VALIDATION_ERROR") {
    let shown = false;
    for (const [name, messages] of Object.entries(error.errors)) {
      shown = setFieldError(form, name, [].concat(messages)[0]) || shown;
    }
    if (!shown) setFormError(form, "Revisa los datos.");
  } else if (error.code === "ACCOUNT_EXISTS") {
    // Someone created the account meanwhile: ask for the password instead.
    invitation.hasAccount = true;
    show("accept");
  } else if (error.code === "NETWORK") {
    setFormError(form, MESSAGES.NETWORK[1]);
  } else {
    setFormError(form, MESSAGES.UNKNOWN[1]);
  }
}

async function submitWith(form, work) {
  const button = form.querySelector("button[type=submit]");
  const label = button.textContent;
  clearErrors(form);
  button.disabled = true;
  button.textContent = "Un momento…";
  try {
    showDone(await work());
  } catch (error) {
    await signOut();
    handleSubmitError(form, error instanceof ApiError ? error : new ApiError(0, "UNKNOWN"));
  } finally {
    button.disabled = false;
    button.textContent = label;
  }
}

function onJoin(event) {
  event.preventDefault();
  const form = event.currentTarget;
  const fullName = form.fullName.value.trim();
  const phone = form.phone.value.replace(/[\s()-]/g, "");
  const password = form.password.value;

  clearErrors(form);
  const problems = [
    !fullName && ["fullName", "Escribe tu nombre."],
    phone && !PHONE.test(phone) && ["phone", "El celular empieza con + y tiene de 8 a 15 dígitos."],
    (password.length < 8 || password.length > 72) && ["password", "La clave tiene de 8 a 72 caracteres."],
  ].filter(Boolean);
  for (const [name, message] of problems) setFieldError(form, name, message);
  if (problems.length > 0) return;

  submitWith(form, async () => {
    await request(invitationUrl("/join"), json({ fullName, password, phone: phone || null }));
    await signIn(password);
    return accept();
  });
}

function onAccept(event) {
  event.preventDefault();
  const form = event.currentTarget;
  const password = form.password.value;
  clearErrors(form);
  if (!password) {
    setFieldError(form, "password", "Escribe tu clave.");
    return;
  }

  submitWith(form, async () => {
    await signIn(password);
    return accept();
  });
}

async function start() {
  try {
    config = await request("/invite/assets/config.json");
    if (!config.supabaseUrl || !config.publicKey) {
      showProblem("NOT_CONFIGURED");
      return;
    }
    config.supabaseUrl = config.supabaseUrl.replace(/\/+$/, "");
    if (!token) {
      showProblem("INVITATION_EXPIRED");
      return;
    }
    invitation = await request(invitationUrl());
  } catch (error) {
    showProblem(error instanceof ApiError && error.status === 404 ? "INVITATION_EXPIRED" : error.code);
    return;
  }

  const color = (invitation.primaryColor ?? "").toUpperCase();
  if (TESTED_COLORS.includes(color)) document.documentElement.classList.add(`brand-${color.slice(1).toLowerCase()}`);
  for (const element of $$("[data-academy]")) element.textContent = invitation.academyName;
  for (const element of $$("[data-role]")) element.textContent = ROLES[invitation.role] ?? invitation.role;
  for (const element of $$("[data-email]")) element.value = invitation.email;
  document.title = `Invitación a ${invitation.academyName} · PlayerTech`;

  show(invitation.hasAccount ? "accept" : "join");
}

$("#join-form").addEventListener("submit", onJoin);
$("#accept-form").addEventListener("submit", onAccept);
start();
