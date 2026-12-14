import { describe, it, expect, vi, beforeEach, afterEach } from "vitest";

const authMock = vi.fn();

vi.mock("@/auth", () => ({
  auth: () => authMock(),
}));

import { apiFetch } from "@/lib/api-client";

describe("apiFetch", () => {
  const originalEnv = { ...process.env };
  const fetchMock = vi.fn();

  beforeEach(() => {
    vi.stubGlobal("fetch", fetchMock);
    process.env.BACKEND_API_URL = "http://backend.test/api";
    authMock.mockReset();
    fetchMock.mockReset();
  });

  afterEach(() => {
    process.env = { ...originalEnv };
    vi.unstubAllGlobals();
  });

  it("inyecta automáticamente el Bearer token de la sesión en entorno servidor y usa cache no-store", async () => {
    authMock.mockResolvedValue({ user: { token: "session-jwt-123" } });
    fetchMock.mockResolvedValue(
      new Response(JSON.stringify({ ok: true }), {
        status: 200,
        headers: { "Content-Type": "application/json" },
      })
    );

    const data = await apiFetch<{ ok: boolean }>("gerencias");

    expect(data).toEqual({ ok: true });
    expect(authMock).toHaveBeenCalledTimes(1);
    expect(fetchMock).toHaveBeenCalledWith(
      "http://backend.test/api/gerencias",
      expect.objectContaining({
        cache: "no-store",
        headers: expect.objectContaining({
          "Content-Type": "application/json",
          Authorization: "Bearer session-jwt-123",
        }),
      })
    );
  });

  it("usa el token explícito sin invocar auth() cuando se proporciona en options", async () => {
    fetchMock.mockResolvedValue(
      new Response(JSON.stringify({ items: [] }), { status: 200 })
    );

    await apiFetch("/menu", { token: "explicit-jwt" });

    expect(authMock).not.toHaveBeenCalled();
    expect(fetchMock).toHaveBeenCalledWith(
      "http://backend.test/api/menu",
      expect.objectContaining({
        headers: expect.objectContaining({
          Authorization: "Bearer explicit-jwt",
        }),
      })
    );
  });

  it("continúa sin cabecera Authorization si auth() falla o no hay sesión", async () => {
    authMock.mockRejectedValue(new Error("No session context"));
    fetchMock.mockResolvedValue(
      new Response(JSON.stringify({ public: true }), { status: 200 })
    );

    await apiFetch("/auth/login", { method: "POST", body: "{}" });

    const [, init] = fetchMock.mock.calls[0];
    expect((init.headers as Record<string, string>).Authorization).toBeUndefined();
  });

  it("extrae mensajes estructurados del backend ante errores HTTP (401/400/500)", async () => {
    authMock.mockResolvedValue(null);
    fetchMock.mockResolvedValue(
      new Response(JSON.stringify({ Mensaje: "No autorizado para esta acción" }), {
        status: 403,
        statusText: "Forbidden",
      })
    );

    await expect(apiFetch("/documentos/solicitudes/admin")).rejects.toThrow(
      "No autorizado para esta acción"
    );
  });

  it("usa el mensaje HTTP por defecto cuando el error no devuelve JSON válido", async () => {
    authMock.mockResolvedValue(null);
    fetchMock.mockResolvedValue(
      new Response("<html>502 Bad Gateway</html>", {
        status: 502,
        statusText: "Bad Gateway",
      })
    );

    await expect(apiFetch("/health")).rejects.toThrow("HTTP Error 502: Bad Gateway");
  });

  it("retorna objeto vacío cuando el backend responde 204 No Content", async () => {
    authMock.mockResolvedValue({ user: { token: "jwt" } });
    fetchMock.mockResolvedValue(new Response(null, { status: 204 }));

    const result = await apiFetch("/gerencias/1", { method: "DELETE" });
    expect(result).toEqual({});
  });
});
