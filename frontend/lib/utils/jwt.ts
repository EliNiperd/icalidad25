/**
 * Utilidades puras (compatibles con Edge Runtime y Node.js) para validar
 * expiración de tokens JWT sin dependencias nativas.
 */

export function decodeJwtExp(jwt: string | undefined | null): number | null {
  if (!jwt || typeof jwt !== "string") return null;

  const parts = jwt.split(".");
  if (parts.length !== 3) return null;

  try {
    const base64 = parts[1].replace(/-/g, "+").replace(/_/g, "/");
    const padded = base64.padEnd(base64.length + ((4 - (base64.length % 4)) % 4), "=");
    const json = atob(padded);
    const payload = JSON.parse(json) as { exp?: unknown };
    return typeof payload.exp === "number" ? payload.exp : null;
  } catch {
    return null;
  }
}

export function isJwtExpired(
  jwt: string | undefined | null,
  nowSeconds: number = Math.floor(Date.now() / 1000)
): boolean {
  const exp = decodeJwtExp(jwt);
  if (exp === null) return false;
  return nowSeconds >= exp;
}

export function isSessionTokenExpired(
  token: { customExp?: unknown; token?: unknown } | null | undefined,
  nowSeconds: number = Math.floor(Date.now() / 1000)
): boolean {
  if (!token) return true;

  if (typeof token.customExp === "number" && nowSeconds >= token.customExp) {
    return true;
  }

  if (typeof token.token === "string" && isJwtExpired(token.token, nowSeconds)) {
    return true;
  }

  return false;
}
