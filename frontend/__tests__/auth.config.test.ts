import { describe, it, expect } from "vitest";
import { authConfig } from "@/auth.config";

const callAuthorized = (pathname: string, hasUser: boolean) => {
  const nextUrl = new URL(`http://localhost:3000${pathname}`) as any;
  const auth = hasUser
    ? ({ user: { id: "1", name: "Admin", token: "jwt-token" } } as any)
    : null;

  return authConfig.callbacks.authorized({
    auth,
    request: { nextUrl } as any,
  });
};

describe("authConfig.callbacks.authorized", () => {
  it("bloquea el acceso a rutas protegidas /icalidad/* cuando no hay sesión", () => {
    expect(callAuthorized("/icalidad/dashboard", false)).toBe(false);
    expect(callAuthorized("/icalidad/documentos/solicitudes/admin", false)).toBe(false);
  });

  it("permite el acceso a rutas protegidas /icalidad/* cuando el usuario está autenticado", () => {
    expect(callAuthorized("/icalidad/dashboard", true)).toBe(true);
    expect(callAuthorized("/icalidad/gerencia", true)).toBe(true);
  });

  it("redirige a /icalidad/dashboard si un usuario autenticado visita /login", () => {
    const result = callAuthorized("/login", true);
    expect(result).toBeInstanceOf(Response);
    const response = result as Response;
    expect(response.status).toBe(302);
    expect(response.headers.get("location")).toBe(
      "http://localhost:3000/icalidad/dashboard"
    );
  });

  it("permite el acceso público a /login y recuperación sin sesión", () => {
    expect(callAuthorized("/login", false)).toBe(true);
    expect(callAuthorized("/login/recuperar", false)).toBe(true);
    expect(callAuthorized("/login/restablecer", false)).toBe(true);
  });
});
