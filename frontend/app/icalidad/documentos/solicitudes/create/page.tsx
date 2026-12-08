import { getSolicitudCatalogos } from "@/lib/data/solicitudes";
import { CreateSolicitudForm } from "@/app/ui/documentos/solicitudes/create-solicitud-form";

interface CreateSolicitudPageProps {
  searchParams?: Promise<{
    tipo?: string;
  }>;
}

export default async function CreateSolicitudPage({
  searchParams,
}: CreateSolicitudPageProps) {
  const resolved = searchParams ? await searchParams : {};
  const initialTipo = resolved.tipo ? Number(resolved.tipo) : 1;
  const catalogos = await getSolicitudCatalogos();

  if (!catalogos) {
    return (
      <div className="rounded-lg border border-error/40 bg-error/10 p-6 text-center text-sm text-error">
        No se pudieron cargar los catálogos para crear la solicitud o no tienes permisos en Poder Documental.
      </div>
    );
  }

  return (
    <div className="space-y-4 max-w-5xl mx-auto">
      <div className="py-2">
        <h1 className="text-3xl font-bold text-text-primary">Nueva Solicitud de Documento</h1>
        <p className="text-sm text-text-secondary">
          Solicita la creación, modificación, inactivación o remisión de un documento controlado.
        </p>
      </div>

      <CreateSolicitudForm catalogos={catalogos} initialTipo={initialTipo} />
    </div>
  );
}
