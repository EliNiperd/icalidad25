"use client";

import { Button } from "@/components/ui/button";
import Link from "next/link";
import { deleteTipoDocumento } from "@/lib/data/tipos-documentos";
import { useState } from "react";
import { PencilIcon, Trash2, LoaderPinwheel } from "lucide-react";
import { toast } from "sonner";

export default function TipoDocumentoActions({
  idTipoDocumento,
}: {
  idTipoDocumento: number;
}) {
  const [isDeleting, setIsDeleting] = useState(false);

  const confirmDelete = () => {
    toast.warning("¿Estás seguro de que quieres eliminar este tipo de documento?", {
      position: "top-center",
      duration: Infinity,
      action: {
        label: "Eliminar",
        onClick: () => handleDelete(),
      },
      cancel: {
        label: "Cancelar",
        onClick: () => toast.dismiss(),
      },
    });
  };

  const handleDelete = async () => {
    setIsDeleting(true);
    try {
      const result = await deleteTipoDocumento(idTipoDocumento);
      if (result.Resultado < 0) {
        toast.error(`Error al eliminar: ${result.Mensaje}`, {
          position: "top-center",
        });
      } else {
        toast.success("Tipo de documento eliminado exitosamente.", {
          position: "top-center",
        });
      }
    } catch (error) {
      console.error("Error al eliminar tipo de documento:", error);
      toast.error("Error inesperado al eliminar el tipo de documento.", {
        position: "top-center",
      });
    } finally {
      setIsDeleting(false);
    }
  };

  return (
    <div className="flex space-x-2">
      <Link href={`/icalidad/documentos/tipos/${idTipoDocumento}/edit`} className="mr-2">
        <Button variant="outline" size="sm">
          <span className="hidden md:block">Editar</span>
          <PencilIcon className="ml-1 h-4 w-4" />
        </Button>
      </Link>
      <Button
        variant="destructive"
        size="sm"
        onClick={confirmDelete}
        disabled={isDeleting}
      >
        <span className="hidden md:block">
          {isDeleting ? "Eliminando..." : "Eliminar"}
        </span>
        {isDeleting ? (
          <LoaderPinwheel className="ml-1 h-4 w-4 animate-spin" />
        ) : (
          <Trash2 className="ml-1 h-4 w-4" />
        )}
      </Button>
    </div>
  );
}
