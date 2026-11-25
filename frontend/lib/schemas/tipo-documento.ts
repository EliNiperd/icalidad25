import { z } from "zod";

export interface TipoDocumento {
  IdTipoDocumento: number;
  ClaveTipoDocumento: string;
  NombreTipoDocumento: string;
  Registro: boolean;
  DocumentoExterno: boolean;
  DocumentoEsp: boolean;
  IdEstatusTipoDocumento: boolean;
  Estatus?: string;
  Imprimir: boolean;
  GuardarComo: boolean;
  CodigoLibre: boolean;
  CodigoDependiente: boolean;
  CodigoPadre: boolean;
  TiempoRevisionLimite: number;
  Proceso: boolean;
  NumeroRevisionInicial: number;
  IdRevisionTecnica: number | null;
}

export const tipoDocumentoSchema = z.object({
  IdTipoDocumento: z.number().optional(),
  ClaveTipoDocumento: z
    .string()
    .trim()
    .min(1, "La clave es requerida")
    .max(20, "La clave no debe exceder 20 caracteres"),
  NombreTipoDocumento: z
    .string()
    .trim()
    .min(1, "El nombre es requerido")
    .max(100, "El nombre no debe exceder 100 caracteres"),
  IdEstatusTipoDocumento: z.boolean().default(true),

  // Reglas de Codificación
  CodigoLibre: z.boolean().default(false),
  CodigoDependiente: z.boolean().default(false),
  CodigoPadre: z.boolean().default(false),
  NumeroRevisionInicial: z.coerce.number().int().min(0, "Debe ser mayor o igual a 0").default(0),

  // Control de Distribución y Revisión
  TiempoRevisionLimite: z.coerce.number().int().min(1, "Debe ser al menos 1 día").default(365),
  Imprimir: z.boolean().default(false),
  GuardarComo: z.boolean().default(false),
  IdRevisionTecnica: z.preprocess(
    (val) => (val === "" || val === null || val === undefined ? null : Number(val)),
    z.number().int().min(1, "Debe ser mayor o igual a 1").nullable().optional()
  ),

  // Clasificación
  Registro: z.boolean().default(false),
  DocumentoExterno: z.boolean().default(false),
  DocumentoEsp: z.boolean().default(false),
  Proceso: z.boolean().default(true),
});

export type TipoDocumentoFormData = z.infer<typeof tipoDocumentoSchema>;
