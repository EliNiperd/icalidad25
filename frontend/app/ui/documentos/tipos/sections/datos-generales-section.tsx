import { UseFormRegister, FieldErrors } from "react-hook-form";
import { TipoDocumentoFormData } from "@/lib/schemas/tipo-documento";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import {
  Card,
  CardContent,
  CardDescription,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";

interface SectionProps {
  register: UseFormRegister<TipoDocumentoFormData>;
  errors: FieldErrors<TipoDocumentoFormData>;
}

export function DatosGeneralesSection({ register, errors }: SectionProps) {
  return (
    <Card>
      <CardHeader>
        <CardTitle>1. Datos Generales</CardTitle>
        <CardDescription>
          Identificación principal y estado operativo del tipo de documento.
        </CardDescription>
      </CardHeader>
      <CardContent className="grid grid-cols-1 gap-4 md:grid-cols-2">
        <div className="space-y-2">
          <Label htmlFor="ClaveTipoDocumento">Clave *</Label>
          <Input
            id="ClaveTipoDocumento"
            placeholder="Ej. PR, IN, MN"
            {...register("ClaveTipoDocumento")}
          />
          {errors.ClaveTipoDocumento && (
            <p className="text-sm text-red-500">
              {errors.ClaveTipoDocumento.message}
            </p>
          )}
        </div>

        <div className="space-y-2">
          <Label htmlFor="NombreTipoDocumento">Nombre *</Label>
          <Input
            id="NombreTipoDocumento"
            placeholder="Ej. Procedimientos"
            {...register("NombreTipoDocumento")}
          />
          {errors.NombreTipoDocumento && (
            <p className="text-sm text-red-500">
              {errors.NombreTipoDocumento.message}
            </p>
          )}
        </div>

        <div className="flex items-center space-x-2 pt-2">
          <input
            id="IdEstatusTipoDocumento"
            type="checkbox"
            className="h-4 w-4 rounded border-gray-300"
            {...register("IdEstatusTipoDocumento")}
          />
          <Label htmlFor="IdEstatusTipoDocumento">Activo</Label>
        </div>
      </CardContent>
    </Card>
  );
}
