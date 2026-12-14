import { describe, it, expect, vi, afterEach } from "vitest";
import { authConfig } from "@/auth.config";

function makeJwt(exp: number): string {
  const header = Buffer.from(JSON.stringify({ alg: "HS256", typ: "JWT" })).toString("base64url");
  const body = Buffer.from(JSON.stringify({ exp })).toString("base64url");
  return `${header}.${body}.sig`;
}

const callAuthorized = (pathname: string, user: Record<string, unknown> | null) => {
  const nextUrl = new URL(`http://localhost:3000${pathname}`) as any;
  const auth = user ? ({ user } as any) : null;

  return authConfig.callbacks.authorized({
    auth,
    request: { nextUrl } as any,
  });
};

describe("authConfig.callbacks.authorized", () => {
  it("bloquea el acceso a rutas protegidas /icalidad/* cuando no hay sesión", () => {
    expect(callAuthorized("/icalidad/dashboard", null)).toBe(false);
    expect(callAuthorized("/icalidad/documentos/solicitudes/admin", null)).toBe(false);
  });

  it("bloquea el acceso si auth.user no tiene id válido (sesión incompleta/corrupta)", () => {
    expect(callAuthorized("/icalidad/dashboard", { id: "" })).toBe(false);
    expect(callAuthorized("/login", { id: "" })).toBe(true);
  });

  it("permite el acceso a rutas protegidas /icalidad/* cuando el usuario está autenticado", () => {
    expect(
      callAuthorized("/icalidad/dashboard", { id: "1", name: "Admin", token: "jwt-token" })
    ).toBe(true);
    expect(
      callAuthorized("/icalidad/gerencia", { id: "1", name: "Admin", token: "jwt-token" })
    ).toBe(true);
  });

  it("redirige a /icalidad/dashboard si un usuario autenticado visita /login", () => {
    const result = callAuthorized("/login", { id: "1", name: "Admin", token: "jwt-token" });
    expect(result).toBeInstanceOf(Response);
    const response = result as Response;
    expect(response.status).toBe(302);
    expect(response.headers.get("location")).toBe(
      "http://localhost:3000/icalidad/dashboard"
    );
  });

  it("permite el acceso público a /login y recuperación sin sesión", () => {
    expect(callAuthorized("/login", null)).toBe(true);
    expect(callAuthorized("/login/recuperar", null)).toBe(true);
    expect(callAuthorized("/login/restablecer", null)).toBe(true);
  });
});

describe("authConfig.callbacks.jwt (prevención de bucle de redirección por JWT expirado)", () => {
  afterEach(() => {
    vi.useRealTimers();
  });

  it("asigna customExp de 8 horas sin Recordarme y 30 días con Recordarme", () => {
    vi.useFakeTimers();
    const fixedNow = new Date("2026-12-14T12:00:00Z");
    vi.setSystemTime(fixedNow);
    const nowSec = Math.floor(fixedNow.getTime() / 1000);

    const token8h = authConfig.callbacks.jwt({
      token: {} as any,
      user: {
        id: "7",
        username: "eli",
        token: makeJwt(nowSec + 86400),
        rememberMe: false,
      } as any,
      account: null,
    } as any) as any;

    expect(token8h.customExp).toBe(nowSec + 8 * 60 * 60);

    const token30d = authConfig.callbacks.jwt({
      token: {} as any,
      user: {
        id: "7",
        username: "eli",
        token: makeJwt(nowSec + 40 * 86400),
        rememberMe: true,
      } as any,
      account: null,
    } as any) as any;

    expect(token30d.customExp).toBe(nowSec + 30 * 24 * 60 * 60);
  });

  it("retorna null en authConfig (usado por proxy.ts y auth.ts) cuando customExp vence", () => {
    vi.useFakeTimers();
    const now = new Date("2026-12-14T20:00:01Z");
    vi.setSystemTime(now);
    const nowSec = Math.floor(now.getTime() / 1000);

    const result = authConfig.callbacks.jwt({
      token: {
        id: "7",
        customExp: nowSec - 1,
        token: makeJwt(nowSec + 3600),
      } as any,
      user: undefined as any,
      account: null,
    } as any);

    expect(result).toBeNull();
  });

  it("retorna null cuando el JWT del backend expira aunque customExp siga vigente", () => {
    vi.useFakeTimers();
    const now = new Date("2026-12-14T20:00:01Z");
    vi.setSystemTime(now);
    const nowSec = Math.floor(now.getTime() / 1000);

    const result = authConfig.callbacks.jwt({
      token: {
        id: "7",
        customExp: nowSec + 30 * 86400,
        token: makeJwt(nowSec - 10),
      } as any,
      user: undefined as any,
      account: null,
    } as any);

    expect(result).toBeNull();
  });
});
