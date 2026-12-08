import { getMisSolicitudes } from "@/lib/data/solicitudes";
import { SolicitudesTableWrapper } from "./solicitudes-table-wrapper";

interface MisSolicitudesTableProps {
  query: string;
  idTipoSolicitud?: number;
  idEstatusSolicitud?: number;
  currentPage: number;
  pageSize: number;
  sortBy: string;
  sortOrder: "asc" | "desc";
}

export default async function MisSolicitudesTable({
  query,
  idTipoSolicitud,
  idEstatusSolicitud,
  currentPage,
  pageSize,
  sortBy,
  sortOrder,
}: MisSolicitudesTableProps) {
  const { solicitudes, totalPages, totalRecords, forbidden, errorMessage } =
    await getMisSolicitudes(
      query,
      idTipoSolicitud,
      idEstatusSolicitud,
      currentPage,
      pageSize,
      sortBy,
      sortOrder
    );

  if (forbidden) {
    return (
      <div className="rounded-lg border border-error/40 bg-error/10 p-6 text-center text-sm text-error">
        {errorMessage ||
          "No tienes el rol Poder Documental Usuario requerido para acceder a Mis Solicitudes."}
      </div>
    );
  }

  return (
    <SolicitudesTableWrapper
      solicitudes={solicitudes}
      totalRecords={totalRecords}
      totalPages={totalPages}
      pageSize={pageSize}
      mode="user"
    />
  );
}
