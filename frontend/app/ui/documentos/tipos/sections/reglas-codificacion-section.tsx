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

export function ReglasCodificacionSection({ register, errors }: SectionProps) {
  return (
    <Card>
      <CardHeader>
        <CardTitle>2. Reglas de Codificación</CardTitle>
        <CardDescription>
          Define cómo se genera el código y la revisión inicial de los documentos de este tipo.
        </CardDescription>
      </CardHeader>
      <CardContent className="grid grid-cols-1 gap-4 md:grid-cols-2">
        <div className="space-y-2">
          <Label htmlFor="NumeroRevisionInicial">Número de Revisión Inicial</Label>
          <Input
            id="NumeroRevisionInicial"
            type="number"
            min={0}
            {...register("NumeroRevisionInicial")}
          />
          {errors.NumeroRevisionInicial && (
            <p className="text-sm text-red-500">
              {errors.NumeroRevisionInicial.message}
            </p>
          )}
        </div>

        <div className="space-y-3 pt-2">
          <div className="flex items-center space-x-2">
            <input
              id="CodigoLibre"
              type="checkbox"
              className="h-4 w-4 rounded border-gray-300"
              {...register("CodigoLibre")}
            />
            <Label htmlFor="CodigoLibre">Código Libre</Label>
          </div>

          <div className="flex items-center space-x-2">
            <input
              id="CodigoDependiente"
              type="checkbox"
              className="h-4 w-4 rounded border-gray-300"
              {...register("CodigoDependiente")}
            />
            <Label htmlFor="CodigoDependiente">Código Dependiente</Label>
          </div>

          <div className="flex items-center space-x-2">
            <input
              id="CodigoPadre"
              type="checkbox"
              className="h-4 w-4 rounded border-gray-300"
              {...register("CodigoPadre")}
            />
            <Label htmlFor="CodigoPadre">Código Padre</Label>
          </div>
        </div>
      </CardContent>
    </Card>
  );
}
