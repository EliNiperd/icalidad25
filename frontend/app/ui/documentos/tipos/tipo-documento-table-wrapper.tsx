"use client";

import { DataTable, type Column } from "@/app/ui/shared/data-table";
import { TipoDocumento } from "@/lib/schemas/tipo-documento";
import TipoDocumentoActions from "@/app/ui/documentos/tipos/tipo-documento-actions";

interface TipoDocumentoTableWrapperProps {
  tiposDocumentos: TipoDocumento[];
  totalRecords: number;
  totalPages: number;
  pageSize: number;
  defaultSortBy: string;
  defaultSortOrder: "asc" | "desc";
  searchPlaceholder?: string;
  showRowNumber?: boolean;
}

export default function TipoDocumentoTableWrapper({
  tiposDocumentos,
  totalRecords,
  totalPages,
  pageSize,
  defaultSortBy,
  defaultSortOrder,
  searchPlaceholder,
  showRowNumber,
}: TipoDocumentoTableWrapperProps) {
  const columns: Column<TipoDocumento>[] = [
    { key: "ClaveTipoDocumento", header: "Clave", sortable: true },
    { key: "NombreTipoDocumento", header: "Nombre", sortable: true },
    { key: "TiempoRevisionLimite", header: "Revisión (días)", sortable: true },
    {
      key: "IdEstatusTipoDocumento",
      header: "Estatus",
      sortable: true,
      renderType: "Estatus",
    },
  ];

  return (
    <DataTable
      data={tiposDocumentos}
      columns={columns}
      totalRecords={totalRecords}
      totalPages={totalPages}
      pageSize={pageSize}
      defaultSortBy={defaultSortBy}
      defaultSortOrder={defaultSortOrder}
      searchPlaceholder={searchPlaceholder}
      renderActions={(row) => (
        <TipoDocumentoActions idTipoDocumento={row.IdTipoDocumento} />
      )}
      showRowNumber={showRowNumber}
    />
  );
}
