"use client";

import { ESTATUS_SOLICITUD, TIPO_SOLICITUD } from "@/lib/schemas/solicitud";

export function TipoSolicitudBadge({
  idTipo,
  label,
}: {
  idTipo: number;
  label: string;
}) {
  const styles: Record<number, string> = {
    [TIPO_SOLICITUD.NUEVO]:
      "bg-primary-100 text-primary-700 border-primary-300 dark:bg-primary-900/40 dark:text-primary-200 dark:border-primary-700",
    [TIPO_SOLICITUD.MODIFICACION]:
      "bg-amber-100 text-amber-800 border-amber-300 dark:bg-amber-900/40 dark:text-amber-200 dark:border-amber-700",
    [TIPO_SOLICITUD.INACTIVACION]:
      "bg-error/15 text-error border-error/30",
    [TIPO_SOLICITUD.REMISION]:
      "bg-emerald-100 text-emerald-800 border-emerald-300 dark:bg-emerald-900/40 dark:text-emerald-200 dark:border-emerald-700",
  };

  return (
    <span
      className={`px-2.5 py-0.5 inline-flex items-center text-xs font-semibold rounded-full border ${
        styles[idTipo] || "bg-bg-secondary text-text-secondary border-border-default"
      }`}
    >
      {label}
    </span>
  );
}

export function EstatusSolicitudBadge({
  idEstatus,
  label,
}: {
  idEstatus: number;
  label: string;
}) {
  const styles: Record<number, string> = {
    [ESTATUS_SOLICITUD.PROCESO]:
      "bg-amber-100 text-amber-800 border-amber-300 dark:bg-amber-900/40 dark:text-amber-200 dark:border-amber-700",
    [ESTATUS_SOLICITUD.ACEPTADA]:
      "bg-success/20 text-success border-success/30",
    [ESTATUS_SOLICITUD.RECHAZADA]:
      "bg-error/20 text-error border-error/30",
  };

  return (
    <span
      className={`px-2.5 py-0.5 inline-flex items-center text-xs font-semibold rounded-full border ${
        styles[idEstatus] || "bg-bg-secondary text-text-secondary border-border-default"
      }`}
    >
      {label}
    </span>
  );
}
