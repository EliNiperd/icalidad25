import { getTiposDocumentos } from "@/lib/data/tipos-documentos";
import TipoDocumentoTableWrapper from "@/app/ui/documentos/tipos/tipo-documento-table-wrapper";

interface TiposDocumentosTableProps {
  query: string;
  currentPage: number;
  pageSize: number;
  sortBy: string;
  sortOrder: "asc" | "desc";
}

export default async function TiposDocumentosTable({
  query,
  currentPage,
  pageSize,
  sortBy,
  sortOrder,
}: TiposDocumentosTableProps) {
  const { tiposDocumentos, totalPages, totalRecords } = await getTiposDocumentos(
    query,
    currentPage,
    pageSize,
    sortBy,
    sortOrder
  );

  return (
    <TipoDocumentoTableWrapper
      tiposDocumentos={tiposDocumentos}
      totalRecords={totalRecords}
      totalPages={totalPages}
      pageSize={pageSize}
      defaultSortBy={sortBy}
      defaultSortOrder={sortOrder}
      searchPlaceholder="Buscar por clave, nombre o estatus..."
      showRowNumber={true}
    />
  );
}
