import { Suspense } from "react";
import { TableSkeleton } from "@/app/ui/shared/skeletons";
import { getConfiguracionDocumento } from "@/lib/data/solicitudes";
import AdminSolicitudesTable from "@/app/ui/documentos/solicitudes/admin-solicitudes-table";
import { SolicitudFilters } from "@/app/ui/documentos/solicitudes/solicitud-filters";
import { RemisionConfigSwitch } from "@/app/ui/documentos/solicitudes/remision-config-switch";

interface AdminSolicitudesPageProps {
  searchParams?: Promise<{
    query?: string;
    tipo?: string;
    estatus?: string;
    page?: string;
    sortBy?: string;
    sortOrder?: "asc" | "desc";
  }>;
}

export default async function AdminSolicitudesPage({
  searchParams,
}: AdminSolicitudesPageProps) {
  const resolved = searchParams ? await searchParams : {};
  const query = resolved.query || "";
  const idTipoSolicitud = resolved.tipo ? Number(resolved.tipo) : undefined;
  const idEstatusSolicitud = resolved.estatus ? Number(resolved.estatus) : undefined;
  const currentPage = Number(resolved.page) || 1;
  const sortBy = resolved.sortBy || "FechaAlta";
  const sortOrder = resolved.sortOrder || "desc";
  const pageSize = 10;

  const configuracion = await getConfiguracionDocumento();

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap justify-between items-center gap-4 py-2">
        <div>
          <h1 className="text-3xl font-bold text-text-primary">
            Solicitudes por Atender (Admin)
          </h1>
          <p className="text-sm text-text-secondary">
            Revisa, ajusta la ruta de firmas si es necesario y aprueba o rechaza las solicitudes documentales.
          </p>
        </div>

        {configuracion && (
          <RemisionConfigSwitch
            initialAutoAprobar={configuracion.AutoAprobarRemision}
          />
        )}
      </div>

      <SolicitudFilters />

      <Suspense fallback={<TableSkeleton cols={7} rows={pageSize} />}>
        <AdminSolicitudesTable
          query={query}
          idTipoSolicitud={idTipoSolicitud}
          idEstatusSolicitud={idEstatusSolicitud}
          currentPage={currentPage}
          pageSize={pageSize}
          sortBy={sortBy}
          sortOrder={sortOrder}
        />
      </Suspense>
    </div>
  );
}
