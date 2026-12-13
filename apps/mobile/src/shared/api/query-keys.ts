// Keys that more than one feature invalidates: a feature never imports another (6.5).

/** Everything about the players of an academy: lists, files, guardians and counts. */
export const playersKey = (tenantId: string | undefined) => ["players", tenantId] as const;
