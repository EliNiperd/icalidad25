import { describe, it, expect } from "vitest";
import {
  loginSchema,
  forgotPasswordSchema,
  resetPasswordSchema,
} from "@/lib/schemas/login";
import { tipoDocumentoSchema } from "@/lib/schemas/tipo-documento";

describe("Schemas de autenticación (login.ts)", () => {
  it("valida y recorta espacios en loginSchema", () => {
    const result = loginSchema.safeParse({
      username: "  admin  ",
      password: "secret",
      rememberMe: true,
    });
    expect(result.success).toBe(true);
    if (result.success) {
      expect(result.data.username).toBe("admin");
    }
  });

  it("rechaza usuario vacío o solo espacios en loginSchema", () => {
    const result = loginSchema.safeParse({
      username: "   ",
      password: "secret",
      rememberMe: false,
    });
    expect(result.success).toBe(false);
  });

  it("exige identificador no vacío en forgotPasswordSchema", () => {
    expect(forgotPasswordSchema.safeParse({ identifier: "   " }).success).toBe(false);
    expect(
      forgotPasswordSchema.safeParse({ identifier: "usuario@empresa.com" }).success
    ).toBe(true);
  });

  it("rechaza contraseñas menores a 6 caracteres o que no coinciden en resetPasswordSchema", () => {
    const shortPwd = resetPasswordSchema.safeParse({
      token: "tok-123",
      newPassword: "123",
      confirmPassword: "123",
    });
    expect(shortPwd.success).toBe(false);

    const mismatch = resetPasswordSchema.safeParse({
      token: "tok-123",
      newPassword: "password123",
      confirmPassword: "password456",
    });
    expect(mismatch.success).toBe(false);
    if (!mismatch.success) {
      expect(mismatch.error.issues[0].path).toEqual(["confirmPassword"]);
    }

    const valid = resetPasswordSchema.safeParse({
      token: "tok-123",
      newPassword: "password123",
      confirmPassword: "password123",
    });
    expect(valid.success).toBe(true);
  });
});

describe("tipoDocumentoSchema", () => {
  it("aplica defaults, trim y convierte IdRevisionTecnica vacío a null", () => {
    const result = tipoDocumentoSchema.safeParse({
      ClaveTipoDocumento: "  PRO  ",
      NombreTipoDocumento: "  Procedimiento Operativo  ",
      IdRevisionTecnica: "",
    });

    expect(result.success).toBe(true);
    if (result.success) {
      expect(result.data.ClaveTipoDocumento).toBe("PRO");
      expect(result.data.NombreTipoDocumento).toBe("Procedimiento Operativo");
      expect(result.data.IdRevisionTecnica).toBeNull();
      expect(result.data.TiempoRevisionLimite).toBe(365);
      expect(result.data.NumeroRevisionInicial).toBe(0);
      expect(result.data.Proceso).toBe(true);
    }
  });

  it("rechaza rangos inválidos en TiempoRevisionLimite, NumeroRevisionInicial e IdRevisionTecnica", () => {
    const invalid = tipoDocumentoSchema.safeParse({
      ClaveTipoDocumento: "PRO",
      NombreTipoDocumento: "Procedimiento",
      TiempoRevisionLimite: 0,
      NumeroRevisionInicial: -1,
      IdRevisionTecnica: 0,
    });

    expect(invalid.success).toBe(false);
    if (!invalid.success) {
      const fields = invalid.error.issues.map((i) => i.path[0]);
      expect(fields).toContain("TiempoRevisionLimite");
      expect(fields).toContain("NumeroRevisionInicial");
      expect(fields).toContain("IdRevisionTecnica");
    }
  });
});
