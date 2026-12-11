/** Shape sent from reactive forms: every field optional and nullable (form controls hold null when empty). */
export type Payload<T> = { [K in keyof T]?: T[K] | null };
