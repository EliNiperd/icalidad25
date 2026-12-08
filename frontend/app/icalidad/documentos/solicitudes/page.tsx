import { Suspense } from "react";
import Link from "next/link";
import { Plus } from "lucide-react";
import { Button } from "@/components/ui/button";
import { TableSkeleton } from "@/app/ui/shared/skeletons";
import MisSolicitudesTable from "@/app/ui/documentos/solicitudes/mis-solicitudes-table";
import { SolicitudFilters } from "@/app/ui/documentos/solicitudes/solicitud-filters";

interface MisSolicitudesPageProps {
  searchParams?: Promise<{
    query?: string;
    tipo?: string;
    estatus?: string;
    page?: string;
    sortBy?: string;
    sortOrder?: "asc" | "desc";
  }>;
}

export default async function MisSolicitudesPage({
  searchParams,
}: MisSolicitudesPageProps) {
  const resolved = searchParams ? await searchParams : {};
  const query = resolved.query || "";
  const idTipoSolicitud = resolved.tipo ? Number(resolved.tipo) : undefined;
  const idEstatusSolicitud = resolved.estatus ? Number(resolved.estatus) : undefined;
  const currentPage = Number(resolved.page) || 1;
  const sortBy = resolved.sortBy || "FechaAlta";
  const sortOrder = resolved.sortOrder || "desc";
  const pageSize = 10;

  return (
    <div className="space-y-4">
      <div className="flex flex-wrap justify-between items-center gap-3 py-2">
        <div>
          <h1 className="text-3xl font-bold text-text-primary">Mis Solicitudes</h1>
          <p className="text-sm text-text-secondary">
            Consulta el estatus de tus solicitudes de documentos o registra una nueva.
          </p>
        </div>
        <Link href="/icalidad/documentos/solicitudes/create">
          <Button className="bg-primary-500 border border-primary-500 hover:bg-primary-600 text-white">
            <Plus className="w-5 mr-1" />
            <span>Nueva Solicitud</span>
          </Button>
        </Link>
      </div>

      <SolicitudFilters />

      <Suspense fallback={<TableSkeleton cols={6} rows={pageSize} />}>
        <MisSolicitudesTable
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
