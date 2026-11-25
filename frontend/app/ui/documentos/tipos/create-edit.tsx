"use client";

import { useForm, SubmitHandler, Resolver } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { useRouter } from "next/navigation";
import { useState } from "react";
import { toast } from "sonner";
import {
  tipoDocumentoSchema,
  TipoDocumentoFormData,
  TipoDocumento,
} from "@/lib/schemas/tipo-documento";
import {
  createTipoDocumento,
  updateTipoDocumento,
} from "@/lib/data/tipos-documentos";
import { Button } from "@/components/ui/button";
import { DatosGeneralesSection } from "./sections/datos-generales-section";
import { ReglasCodificacionSection } from "./sections/reglas-codificacion-section";
import { ControlDistribucionSection } from "./sections/control-distribucion-section";
import { ClasificacionSection } from "./sections/clasificacion-section";

interface CreateEditTipoDocumentoFormProps {
  tipoDocumento?: TipoDocumento;
}

export default function CreateEditTipoDocumentoForm({
  tipoDocumento,
}: CreateEditTipoDocumentoFormProps) {
  const router = useRouter();
  const isEditing = !!tipoDocumento;
  const [serverError, setServerError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<TipoDocumentoFormData>({
    resolver: zodResolver(tipoDocumentoSchema) as Resolver<TipoDocumentoFormData>,
    defaultValues: tipoDocumento
      ? {
          IdTipoDocumento: tipoDocumento.IdTipoDocumento,
          ClaveTipoDocumento: tipoDocumento.ClaveTipoDocumento,
          NombreTipoDocumento: tipoDocumento.NombreTipoDocumento,
          IdEstatusTipoDocumento: tipoDocumento.IdEstatusTipoDocumento,
          CodigoLibre: tipoDocumento.CodigoLibre,
          CodigoDependiente: tipoDocumento.CodigoDependiente,
          CodigoPadre: tipoDocumento.CodigoPadre,
          NumeroRevisionInicial: tipoDocumento.NumeroRevisionInicial,
          TiempoRevisionLimite: tipoDocumento.TiempoRevisionLimite,
          Imprimir: tipoDocumento.Imprimir,
          GuardarComo: tipoDocumento.GuardarComo,
          IdRevisionTecnica: tipoDocumento.IdRevisionTecnica,
          Registro: tipoDocumento.Registro,
          DocumentoExterno: tipoDocumento.DocumentoExterno,
          DocumentoEsp: tipoDocumento.DocumentoEsp,
          Proceso: tipoDocumento.Proceso,
        }
      : {
          ClaveTipoDocumento: "",
          NombreTipoDocumento: "",
          IdEstatusTipoDocumento: true,
          CodigoLibre: false,
          CodigoDependiente: false,
          CodigoPadre: false,
          NumeroRevisionInicial: 0,
          TiempoRevisionLimite: 365,
          Imprimir: false,
          GuardarComo: false,
          IdRevisionTecnica: null,
          Registro: false,
          DocumentoExterno: false,
          DocumentoEsp: false,
          Proceso: true,
        },
  });

  const onSubmit: SubmitHandler<TipoDocumentoFormData> = async (data) => {
    setIsSubmitting(true);
    setServerError(null);
    try {
      const result = isEditing
        ? await updateTipoDocumento(tipoDocumento.IdTipoDocumento, data)
        : await createTipoDocumento(data);

      if (result.Resultado < 0) {
        setServerError(result.Mensaje);
        toast.error(result.Mensaje, { position: "top-center" });
      } else {
        toast.success(
          isEditing
            ? "Tipo de documento actualizado exitosamente."
            : "Tipo de documento creado exitosamente.",
          { position: "top-center" }
        );
        router.push("/icalidad/documentos/tipos");
        router.refresh();
      }
    } catch (error) {
      console.error("Error al guardar tipo de documento:", error);
      setServerError("Ocurrió un error inesperado al guardar.");
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
      {serverError && (
        <div className="rounded-md border border-red-300 bg-red-50 p-3 text-sm text-red-700 dark:border-red-800 dark:bg-red-950/50 dark:text-red-400">
          {serverError}
        </div>
      )}

      <DatosGeneralesSection register={register} errors={errors} />
      <ReglasCodificacionSection register={register} errors={errors} />
      <ControlDistribucionSection register={register} errors={errors} />
      <ClasificacionSection register={register} />

      <div className="flex justify-end space-x-3">
        <Button
          type="button"
          variant="outline"
          onClick={() => router.push("/icalidad/documentos/tipos")}
          disabled={isSubmitting}
        >
          Cancelar
        </Button>
        <Button
          type="submit"
          className="bg-primary-500 border border-primary-500 hover:bg-primary-600 text-white dark:hover:bg-primary-700"
          disabled={isSubmitting}
        >
          {isSubmitting
            ? "Guardando..."
            : isEditing
            ? "Actualizar Tipo de Documento"
            : "Crear Tipo de Documento"}
        </Button>
      </div>
    </form>
  );
}
