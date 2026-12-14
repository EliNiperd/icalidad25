import { describe, it, expect } from "vitest";
import {
  decodeJwtExp,
  isJwtExpired,
  isSessionTokenExpired,
} from "@/lib/utils/jwt";

function makeJwt(payload: Record<string, unknown>): string {
  const header = Buffer.from(JSON.stringify({ alg: "HS256", typ: "JWT" })).toString("base64url");
  const body = Buffer.from(JSON.stringify(payload)).toString("base64url");
  return `${header}.${body}.signature`;
}

describe("JWT & Session expiration helpers", () => {
  it("decodifica el claim exp de un JWT válido", () => {
    const jwt = makeJwt({ sub: "1", exp: 1800000000 });
    expect(decodeJwtExp(jwt)).toBe(1800000000);
  });

  it("retorna null de forma segura para JWT malformados o vacíos", () => {
    expect(decodeJwtExp(null)).toBeNull();
    expect(decodeJwtExp("")).toBeNull();
    expect(decodeJwtExp("not-a-jwt")).toBeNull();
    expect(decodeJwtExp("a.!!!invalid!!!.c")).toBeNull();
  });

  it("detecta correctamente si un JWT del backend está expirado o vigente", () => {
    const expiredJwt = makeJwt({ exp: 1000 });
    const activeJwt = makeJwt({ exp: 5000 });

    expect(isJwtExpired(expiredJwt, 1000)).toBe(true);
    expect(isJwtExpired(expiredJwt, 1500)).toBe(true);
    expect(isJwtExpired(activeJwt, 1500)).toBe(false);
  });

  it("marca la sesión como expirada cuando vence customExp aunque el cookie siga vivo", () => {
    const now = 2000;
    expect(
      isSessionTokenExpired(
        { customExp: 1999, token: makeJwt({ exp: 999999 }) },
        now
      )
    ).toBe(true);
  });

  it("marca la sesión como expirada cuando vence el JWT del backend aunque customExp sea de 30 días", () => {
    const now = 2000;
    expect(
      isSessionTokenExpired(
        { customExp: now + 30 * 24 * 3600, token: makeJwt({ exp: 1500 }) },
        now
      )
    ).toBe(true);
  });

  it("permite sesiones vigentes cuando tanto customExp como el JWT del backend están activos", () => {
    const now = 2000;
    expect(
      isSessionTokenExpired(
        { customExp: now + 3600, token: makeJwt({ exp: now + 3600 }) },
        now
      )
    ).toBe(false);
  });
});
