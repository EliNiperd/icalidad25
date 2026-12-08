"use client";

import { useTransition } from "react";
import { usePathname, useRouter, useSearchParams } from "next/navigation";
import { ESTATUS_SOLICITUD, TIPO_SOLICITUD } from "@/lib/schemas/solicitud";

export function SolicitudFilters() {
  const router = useRouter();
  const pathname = usePathname();
  const searchParams = useSearchParams();
  const [isPending, startTransition] = useTransition();

  const currentTipo = searchParams.get("tipo") || "";
  const currentEstatus = searchParams.get("estatus") || "";

  const updateFilter = (key: "tipo" | "estatus", value: string) => {
    const params = new URLSearchParams(searchParams.toString());
    if (value) {
      params.set(key, value);
    } else {
      params.delete(key);
    }
    params.set("page", "1");

    startTransition(() => {
      router.replace(`${pathname}?${params.toString()}`, { scroll: false });
    });
  };

  return (
    <div
      className={`flex flex-wrap items-center gap-3 mb-4 transition-opacity ${
        isPending ? "opacity-60" : "opacity-100"
      }`}
    >
      <div className="flex items-center gap-2">
        <label htmlFor="filter-tipo" className="text-sm font-medium text-text-secondary">
          Tipo:
        </label>
        <select
          id="filter-tipo"
          value={currentTipo}
          onChange={(e) => updateFilter("tipo", e.target.value)}
          className="h-9 rounded-md border border-border-default bg-bg-primary px-3 text-sm text-text-primary focus:outline-none focus:ring-2 focus:ring-primary-500"
        >
          <option value="">Todos</option>
          <option value={TIPO_SOLICITUD.NUEVO}>Nuevo Documento</option>
          <option value={TIPO_SOLICITUD.MODIFICACION}>Modificación</option>
          <option value={TIPO_SOLICITUD.INACTIVACION}>Inactivación</option>
          <option value={TIPO_SOLICITUD.REMISION}>Remisión</option>
        </select>
      </div>

      <div className="flex items-center gap-2">
        <label htmlFor="filter-estatus" className="text-sm font-medium text-text-secondary">
          Estatus:
        </label>
        <select
          id="filter-estatus"
          value={currentEstatus}
          onChange={(e) => updateFilter("estatus", e.target.value)}
          className="h-9 rounded-md border border-border-default bg-bg-primary px-3 text-sm text-text-primary focus:outline-none focus:ring-2 focus:ring-primary-500"
        >
          <option value="">Todos</option>
          <option value={ESTATUS_SOLICITUD.PROCESO}>En Proceso</option>
          <option value={ESTATUS_SOLICITUD.ACEPTADA}>Aceptada</option>
          <option value={ESTATUS_SOLICITUD.RECHAZADA}>Rechazada</option>
        </select>
      </div>
    </div>
  );
}
