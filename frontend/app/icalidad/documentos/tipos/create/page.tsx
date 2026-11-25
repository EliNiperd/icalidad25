import CreateEditTipoDocumentoForm from "@/app/ui/documentos/tipos/create-edit";

export default function CreateTipoDocumentoPage() {
  return (
    <div className="mx-auto max-w-4xl py-4">
      <h1 className="mb-6 text-2xl font-bold">Crear Tipo de Documento</h1>
      <CreateEditTipoDocumentoForm />
    </div>
  );
}
