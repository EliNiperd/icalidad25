import { notFound } from "next/navigation";
import { getTipoDocumentoById } from "@/lib/data/tipos-documentos";
import CreateEditTipoDocumentoForm from "@/app/ui/documentos/tipos/create-edit";

export default async function EditTipoDocumentoPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id } = await params;
  const numericId = Number(id);

  if (Number.isNaN(numericId)) {
    notFound();
  }

  const tipoDocumento = await getTipoDocumentoById(numericId);

  if (!tipoDocumento) {
    notFound();
  }

  return (
    <div className="mx-auto max-w-4xl py-4">
      <h1 className="mb-6 text-2xl font-bold">Editar Tipo de Documento</h1>
      <CreateEditTipoDocumentoForm tipoDocumento={tipoDocumento} />
    </div>
  );
}
