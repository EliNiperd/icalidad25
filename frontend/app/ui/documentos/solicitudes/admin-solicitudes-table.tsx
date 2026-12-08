import { getAdminSolicitudes, getSolicitudCatalogos } from "@/lib/data/solicitudes";
import { SolicitudesTableWrapper } from "./solicitudes-table-wrapper";

interface AdminSolicitudesTableProps {
  query: string;
  idTipoSolicitud?: number;
  idEstatusSolicitud?: number;
  currentPage: number;
  pageSize: number;
  sortBy: string;
  sortOrder: "asc" | "desc";
}

export default async function AdminSolicitudesTable({
  query,
  idTipoSolicitud,
  idEstatusSolicitud,
  currentPage,
  pageSize,
  sortBy,
  sortOrder,
}: AdminSolicitudesTableProps) {
  const [pageData, catalogos] = await Promise.all([
    getAdminSolicitudes(
      query,
      idTipoSolicitud,
      idEstatusSolicitud,
      currentPage,
      pageSize,
      sortBy,
      sortOrder
    ),
    getSolicitudCatalogos(),
  ]);

  if (pageData.forbidden) {
    return (
      <div className="rounded-lg border border-error/40 bg-error/10 p-6 text-center text-sm text-error">
        {pageData.errorMessage ||
          "No tienes el rol Poder Documental Administrador requerido para acceder a esta bandeja."}
      </div>
    );
  }

  return (
    <SolicitudesTableWrapper
      solicitudes={pageData.solicitudes}
      totalRecords={pageData.totalRecords}
      totalPages={pageData.totalPages}
      pageSize={pageSize}
      mode="admin"
      empleados={catalogos?.Empleados || []}
    />
  );
}
