"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { Column, DataTable } from "@/app/ui/shared/data-table";
import {
  ESTATUS_SOLICITUD,
  EmpleadoFirmaOption,
  SolicitudListItem,
} from "@/lib/schemas/solicitud";
import { Button } from "@/components/ui/button";
import { Eye, ShieldCheck } from "lucide-react";
import { EstatusSolicitudBadge, TipoSolicitudBadge } from "./status-badges";
import { SolicitudDetailModal } from "./solicitud-detail-modal";

interface SolicitudesTableWrapperProps {
  solicitudes: SolicitudListItem[];
  totalRecords: number;
  totalPages: number;
  pageSize: number;
  mode: "user" | "admin";
  empleados?: EmpleadoFirmaOption[];
}

export function SolicitudesTableWrapper({
  solicitudes,
  totalRecords,
  totalPages,
  pageSize,
  mode,
  empleados = [],
}: SolicitudesTableWrapperProps) {
  const router = useRouter();
  const [selectedId, setSelectedId] = useState<number | null>(null);
  const [modalOpen, setModalOpen] = useState(false);

  const columns: Column<SolicitudListItem>[] = [
    { key: "Folio", header: "Folio", sortable: true },
    { key: "TipoSolicitud", header: "Tipo", sortable: true },
    { key: "NombreDocumento", header: "Documento", sortable: true },
    ...(mode === "admin"
      ? [{ key: "Solicitante", header: "Solicitante", sortable: true } as Column<SolicitudListItem>]
      : []),
    { key: "FechaAlta", header: "Fecha", sortable: true },
    { key: "Estatus", header: "Estatus", sortable: true },
  ];

  const handleOpenDetail = (id: number) => {
    setSelectedId(id);
    setModalOpen(true);
  };

  const renderCell = (row: SolicitudListItem, column: Column<SolicitudListItem>) => {
    switch (column.key) {
      case "Folio":
        return <span className="font-mono font-semibold text-primary-600 dark:text-primary-400">{row.Folio}</span>;
      case "TipoSolicitud":
        return (
          <TipoSolicitudBadge
            idTipo={row.IdTipoSolicitud}
            label={row.TipoSolicitudNombre}
          />
        );
      case "NombreDocumento":
        return (
          <div className="max-w-md">
            <div className="font-medium text-text-primary truncate">{row.NombreDocumento}</div>
            {row.TipoDocumentoNombre && (
              <div className="text-xs text-text-secondary">
                {row.TipoDocumentoNombre} · Rev. {row.Revision}
              </div>
            )}
          </div>
        );
      case "Solicitante":
        return <span>{row.SolicitanteNombre}</span>;
      case "FechaAlta":
        return row.FechaAlta
          ? new Date(row.FechaAlta).toLocaleDateString("es-MX")
          : "—";
      case "Estatus":
        return (
          <EstatusSolicitudBadge
            idEstatus={row.IdEstatusSolicitud}
            label={row.EstatusSolicitudNombre}
          />
        );
      default:
        return undefined;
    }
  };

  const renderActions = (row: SolicitudListItem) => {
    const isPendingAdmin =
      mode === "admin" && row.IdEstatusSolicitud === ESTATUS_SOLICITUD.PROCESO;

    return (
      <div className="flex justify-end gap-2">
        <Button
          type="button"
          size="sm"
          variant={isPendingAdmin ? "default" : "outline"}
          onClick={() => handleOpenDetail(row.IdSolicitud)}
          className={
            isPendingAdmin
              ? "bg-primary-500 hover:bg-primary-600 text-white"
              : "border-border-default"
          }
        >
          {isPendingAdmin ? (
            <>
              <ShieldCheck className="h-4 w-4 mr-1" />
              Atender
            </>
          ) : (
            <>
              <Eye className="h-4 w-4 mr-1" />
              Ver
            </>
          )}
        </Button>
      </div>
    );
  };

  return (
    <>
      <DataTable
        data={solicitudes}
        columns={columns}
        totalRecords={totalRecords}
        totalPages={totalPages}
        pageSize={pageSize}
        defaultSortBy="FechaAlta"
        defaultSortOrder="desc"
        searchPlaceholder="Buscar por folio, documento o solicitante..."
        renderCell={renderCell}
        renderActions={renderActions}
        showRowNumber
      />

      <SolicitudDetailModal
        solicitudId={selectedId}
        open={modalOpen}
        onOpenChange={setModalOpen}
        mode={mode}
        empleados={empleados}
        onActionSuccess={() => router.refresh()}
      />
    </>
  );
}
