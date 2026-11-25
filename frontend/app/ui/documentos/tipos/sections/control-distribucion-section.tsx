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

export function ControlDistribucionSection({ register, errors }: SectionProps) {
  return (
    <Card>
      <CardHeader>
        <CardTitle>3. Control de Distribución y Revisión</CardTitle>
        <CardDescription>
          Permisos de impresión/descarga y periodicidad de revisión normativa.
        </CardDescription>
      </CardHeader>
      <CardContent className="grid grid-cols-1 gap-4 md:grid-cols-2">
        <div className="space-y-2">
          <Label htmlFor="TiempoRevisionLimite">Tiempo Límite de Revisión (días)</Label>
          <Input
            id="TiempoRevisionLimite"
            type="number"
            min={1}
            {...register("TiempoRevisionLimite")}
          />
          {errors.TiempoRevisionLimite && (
            <p className="text-sm text-red-500">
              {errors.TiempoRevisionLimite.message}
            </p>
          )}
        </div>

        <div className="space-y-2">
          <Label htmlFor="IdRevisionTecnica">ID Revisión Técnica (Opcional)</Label>
          <Input
            id="IdRevisionTecnica"
            type="number"
            min={1}
            placeholder="Ej. 1"
            {...register("IdRevisionTecnica")}
          />
          {errors.IdRevisionTecnica && (
            <p className="text-sm text-red-500">
              {errors.IdRevisionTecnica.message}
            </p>
          )}
        </div>

        <div className="flex items-center space-x-2 pt-2">
          <input
            id="Imprimir"
            type="checkbox"
            className="h-4 w-4 rounded border-gray-300"
            {...register("Imprimir")}
          />
          <Label htmlFor="Imprimir">Permitir Imprimir</Label>
        </div>

        <div className="flex items-center space-x-2 pt-2">
          <input
            id="GuardarComo"
            type="checkbox"
            className="h-4 w-4 rounded border-gray-300"
            {...register("GuardarComo")}
          />
          <Label htmlFor="GuardarComo">Permitir Guardar Como (Descarga)</Label>
        </div>
      </CardContent>
    </Card>
  );
}
