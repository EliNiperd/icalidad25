"use client";

import { useMemo, useState, useTransition } from "react";
import { useRouter } from "next/navigation";
import { toast } from "sonner";
import {
  ACTIVIDAD_FIRMA,
  CreateSolicitudPayload,
  SolicitudCatalogos,
  SolicitudFirmaInput,
  TIPO_SOLICITUD,
} from "@/lib/schemas/solicitud";
import { createSolicitud } from "@/lib/data/solicitudes";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { FilePlus2, FileEdit, FileX2, RefreshCw, Plus, Trash2, Info } from "lucide-react";

interface CreateSolicitudFormProps {
  catalogos: SolicitudCatalogos;
  initialTipo?: number;
}

const TIPO_CARDS = [
  {
    id: TIPO_SOLICITUD.NUEVO,
    title: "Nuevo Documento",
    desc: "Crear un documento nuevo e iniciar elaboración y firmas.",
    icon: FilePlus2,
  },
  {
    id: TIPO_SOLICITUD.MODIFICACION,
    title: "Modificación",
    desc: "Actualizar un documento vigente y generar nueva revisión.",
    icon: FileEdit,
  },
  {
    id: TIPO_SOLICITUD.INACTIVACION,
    title: "Inactivación",
    desc: "Dar de baja un documento obsoleto del sistema.",
    icon: FileX2,
  },
  {
    id: TIPO_SOLICITUD.REMISION,
    title: "Remisión",
    desc: "Confirmar vigencia sin cambios de un documento.",
    icon: RefreshCw,
  },
];

export function CreateSolicitudForm({
  catalogos,
  initialTipo = TIPO_SOLICITUD.NUEVO,
}: CreateSolicitudFormProps) {
  const router = useRouter();
  const [isPending, startTransition] = useTransition();

  const validInitial = [1, 2, 3, 4].includes(initialTipo)
    ? initialTipo
    : TIPO_SOLICITUD.NUEVO;

  const [tipoSolicitud, setTipoSolicitud] = useState<number>(validInitial);

  // Campos para Nuevo Documento
  const [idNormativa, setIdNormativa] = useState<number>(0);
  const [idTipoDocumento, setIdTipoDocumento] = useState<number>(0);
  const [idDepartamento, setIdDepartamento] = useState<number>(0);
  const [nombreDocumento, setNombreDocumento] = useState("");
  const [idFormatoArchivo, setIdFormatoArchivo] = useState<number>(0);
  const [idPuesto, setIdPuesto] = useState<number>(0);
  const [idEmpleado, setIdEmpleado] = useState<number>(0);
  const [aplicaExamen, setAplicaExamen] = useState(false);
  const [codigoManual, setCodigoManual] = useState("");
  const [idDocReferencia, setIdDocReferencia] = useState<number>(0);
  const [procesosIds, setProcesosIds] = useState<number[]>([]);
  const [puestosDistribucionIds, setPuestosDistribucionIds] = useState<number[]>([]);
  const [puestoSearch, setPuestoSearch] = useState("");

  // Firmas (Elaboración, Revisión, Autorización) — Forma y Técnica se pre-asignan automáticamente
  const [firmas, setFirmas] = useState<SolicitudFirmaInput[]>([
    { IdActividadFirma: ACTIVIDAD_FIRMA.ELABORACION, IdEmpleado: 0 },
    { IdActividadFirma: ACTIVIDAD_FIRMA.AUTORIZACION, IdEmpleado: 0 },
  ]);

  // Campos para Modificación / Inactivación / Remisión
  const [idDocumentoExistente, setIdDocumentoExistente] = useState<number>(0);
  const [observacion, setObservacion] = useState("");

  const selectedTipoDoc = useMemo(
    () => catalogos.TiposDocumentos.find((t) => t.IdTipoDocumento === idTipoDocumento),
    [catalogos.TiposDocumentos, idTipoDocumento]
  );

  const filteredPuestos = useMemo(() => {
    const q = puestoSearch.trim().toLowerCase();
    if (!q) return catalogos.Puestos;
    return catalogos.Puestos.filter(
      (p) =>
        p.NombrePuesto.toLowerCase().includes(q) ||
        p.NombreDepartamento.toLowerCase().includes(q)
    );
  }, [catalogos.Puestos, puestoSearch]);

  const toggleId = (list: number[], id: number, setter: (v: number[]) => void) => {
    setter(list.includes(id) ? list.filter((x) => x !== id) : [...list, id]);
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();

    let payload: CreateSolicitudPayload;

    if (tipoSolicitud === TIPO_SOLICITUD.NUEVO) {
      const validFirmas = firmas.filter((f) => f.IdEmpleado > 0);
      payload = {
        IdTipoSolicitud: TIPO_SOLICITUD.NUEVO,
        IdNormativa: idNormativa || null,
        IdTipoDocumento: idTipoDocumento || null,
        IdDepartamento: idDepartamento || null,
        NombreDocumento: nombreDocumento.trim(),
        IdPuesto: idPuesto || null,
        IdEmpleado: idEmpleado || null,
        IdFormatoArchivo: idFormatoArchivo || null,
        AplicaExamen: aplicaExamen,
        CodigoManual: selectedTipoDoc?.CodigoLibre ? codigoManual.trim() : null,
        IdDocReferencia: selectedTipoDoc?.CodigoDependiente ? idDocReferencia || null : 0,
        ProcesosIds: procesosIds,
        PuestosDistribucionIds: puestosDistribucionIds,
        Firmas: validFirmas,
        Observacion: observacion.trim() || null,
      };
    } else {
      payload = {
        IdTipoSolicitud: tipoSolicitud,
        IdDocumento: idDocumentoExistente || null,
        Observacion: observacion.trim(),
      };
    }

    startTransition(async () => {
      const res = await createSolicitud(payload);
      if (res.Resultado > 0) {
        toast.success(res.Mensaje);
        router.push("/icalidad/documentos/solicitudes");
      } else {
        toast.error(res.Mensaje);
      }
    });
  };

  const selectClass =
    "w-full h-10 rounded-md border border-border-default bg-bg-primary px-3 text-sm text-text-primary focus:outline-none focus:ring-2 focus:ring-primary-500";

  return (
    <form onSubmit={handleSubmit} className="space-y-6">
      {/* Selector de Tipo de Solicitud */}
      <Card className="bg-bg-primary border-border-default">
        <CardHeader>
          <CardTitle className="text-lg">1. Tipo de Solicitud</CardTitle>
          <CardDescription>
            Selecciona el trámite documental que deseas registrar.
          </CardDescription>
        </CardHeader>
        <CardContent>
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
            {TIPO_CARDS.map((card) => {
              const Icon = card.icon;
              const active = tipoSolicitud === card.id;
              return (
                <button
                  key={card.id}
                  type="button"
                  onClick={() => setTipoSolicitud(card.id)}
                  className={`flex flex-col items-start gap-1.5 rounded-lg border-2 p-3.5 text-left transition-all ${
                    active
                      ? "border-primary-500 bg-primary-50 dark:bg-primary-900/30 shadow-sm"
                      : "border-border-default bg-bg-secondary hover:border-primary-300"
                  }`}
                >
                  <Icon
                    className={`h-5 w-5 ${
                      active ? "text-primary-600 dark:text-primary-400" : "text-text-secondary"
                    }`}
                  />
                  <span className="font-semibold text-sm text-text-primary">{card.title}</span>
                  <span className="text-xs text-text-secondary">{card.desc}</span>
                </button>
              );
            })}
          </div>
        </CardContent>
      </Card>

      {tipoSolicitud === TIPO_SOLICITUD.NUEVO ? (
        <>
          {/* Sección 2: Datos del Documento */}
          <Card className="bg-bg-primary border-border-default">
            <CardHeader>
              <CardTitle className="text-lg">2. Datos del Nuevo Documento</CardTitle>
              <CardDescription>
                Clasificación, responsabilidad y reglas de codificación del documento.
              </CardDescription>
            </CardHeader>
            <CardContent className="grid grid-cols-1 md:grid-cols-2 gap-4">
              <div className="md:col-span-2 space-y-1.5">
                <Label htmlFor="nombre-doc">Nombre del Documento *</Label>
                <Input
                  id="nombre-doc"
                  value={nombreDocumento}
                  onChange={(e) => setNombreDocumento(e.target.value)}
                  placeholder="Ej. Procedimiento de Control de Documentos"
                  maxLength={500}
                  required
                  className="bg-bg-primary border-border-default"
                />
              </div>

              <div className="space-y-1.5">
                <Label htmlFor="tipo-doc">Tipo de Documento *</Label>
                <select
                  id="tipo-doc"
                  value={idTipoDocumento}
                  onChange={(e) => setIdTipoDocumento(Number(e.target.value))}
                  required
                  className={selectClass}
                >
                  <option value={0}>Selecciona un tipo...</option>
                  {catalogos.TiposDocumentos.map((t) => (
                    <option key={t.IdTipoDocumento} value={t.IdTipoDocumento}>
                      {t.ClaveTipoDocumento} - {t.NombreTipoDocumento}
                    </option>
                  ))}
                </select>
              </div>

              <div className="space-y-1.5">
                <Label htmlFor="normativa">Normativa *</Label>
                <select
                  id="normativa"
                  value={idNormativa}
                  onChange={(e) => setIdNormativa(Number(e.target.value))}
                  required
                  className={selectClass}
                >
                  <option value={0}>Selecciona una normativa...</option>
                  {catalogos.Normativas.map((n) => (
                    <option key={n.IdNormativa} value={n.IdNormativa}>
                      {n.ClaveNormativa} - {n.NombreNormativa}
                    </option>
                  ))}
                </select>
              </div>

              <div className="space-y-1.5">
                <Label htmlFor="departamento">Departamento *</Label>
                <select
                  id="departamento"
                  value={idDepartamento}
                  onChange={(e) => setIdDepartamento(Number(e.target.value))}
                  required
                  className={selectClass}
                >
                  <option value={0}>Selecciona un departamento...</option>
                  {catalogos.Departamentos.map((d) => (
                    <option key={d.IdDepartamento} value={d.IdDepartamento}>
                      {d.NombreDepartamento}
                    </option>
                  ))}
                </select>
              </div>

              <div className="space-y-1.5">
                <Label htmlFor="formato">Formato de Archivo *</Label>
                <select
                  id="formato"
                  value={idFormatoArchivo}
                  onChange={(e) => setIdFormatoArchivo(Number(e.target.value))}
                  required
                  className={selectClass}
                >
                  <option value={0}>Selecciona formato...</option>
                  {catalogos.FormatosArchivos.map((f) => (
                    <option key={f.IdFormatoArchivo} value={f.IdFormatoArchivo}>
                      {f.NombreFormatoArchivo} ({f.Extensiones})
                    </option>
                  ))}
                </select>
              </div>

              <div className="space-y-1.5">
                <Label htmlFor="puesto-resp">Puesto Responsable *</Label>
                <select
                  id="puesto-resp"
                  value={idPuesto}
                  onChange={(e) => setIdPuesto(Number(e.target.value))}
                  required
                  className={selectClass}
                >
                  <option value={0}>Selecciona puesto...</option>
                  {catalogos.Puestos.map((p) => (
                    <option key={p.IdPuesto} value={p.IdPuesto}>
                      {p.NombrePuesto}
                    </option>
                  ))}
                </select>
              </div>

              <div className="space-y-1.5">
                <Label htmlFor="emp-resp">Empleado Responsable *</Label>
                <select
                  id="emp-resp"
                  value={idEmpleado}
                  onChange={(e) => setIdEmpleado(Number(e.target.value))}
                  required
                  className={selectClass}
                >
                  <option value={0}>Selecciona empleado...</option>
                  {catalogos.Empleados.map((e) => (
                    <option key={e.IdEmpleado} value={e.IdEmpleado}>
                      {e.NombreEmpleado}
                    </option>
                  ))}
                </select>
              </div>

              {selectedTipoDoc?.CodigoLibre && (
                <div className="space-y-1.5">
                  <Label htmlFor="codigo-manual">Código Manual *</Label>
                  <Input
                    id="codigo-manual"
                    value={codigoManual}
                    onChange={(e) => setCodigoManual(e.target.value)}
                    placeholder="Ej. EXT-ISO-001"
                    maxLength={100}
                    required
                    className="bg-bg-primary border-border-default"
                  />
                </div>
              )}

              {selectedTipoDoc?.CodigoDependiente && (
                <div className="space-y-1.5">
                  <Label htmlFor="doc-ref">Documento Padre de Referencia *</Label>
                  <select
                    id="doc-ref"
                    value={idDocReferencia}
                    onChange={(e) => setIdDocReferencia(Number(e.target.value))}
                    required
                    className={selectClass}
                  >
                    <option value={0}>Selecciona documento padre...</option>
                    {catalogos.DocumentosVigentes.map((d) => (
                      <option key={d.IdDocumento} value={d.IdDocumento}>
                        #{d.IdDocumento} - {d.NombreDocumento} (Rev. {d.RevisionDocumento})
                      </option>
                    ))}
                  </select>
                </div>
              )}

              <div className="md:col-span-2 flex items-center gap-2 pt-1">
                <input
                  id="aplica-examen"
                  type="checkbox"
                  checked={aplicaExamen}
                  onChange={(e) => setAplicaExamen(e.target.checked)}
                  className="h-4 w-4 rounded border-border-default accent-primary-500"
                />
                <Label htmlFor="aplica-examen" className="cursor-pointer">
                  Requiere evaluación/examen en línea para pasar a Implementado
                </Label>
              </div>

              {selectedTipoDoc?.Proceso !== false && catalogos.Procesos.length > 0 && (
                <div className="md:col-span-2 space-y-2 pt-2">
                  <Label>Procesos Relacionados (opcional)</Label>
                  <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-2 max-h-40 overflow-y-auto rounded-md border border-border-default bg-bg-secondary p-3">
                    {catalogos.Procesos.map((proc) => (
                      <label
                        key={proc.IdProceso}
                        className="flex items-center gap-2 text-xs text-text-primary cursor-pointer"
                      >
                        <input
                          type="checkbox"
                          checked={procesosIds.includes(proc.IdProceso)}
                          onChange={() =>
                            toggleId(procesosIds, proc.IdProceso, setProcesosIds)
                          }
                          className="h-4 w-4 accent-primary-500"
                        />
                        <span className="truncate">
                          {proc.ClaveProceso} - {proc.NombreProceso}
                        </span>
                      </label>
                    ))}
                  </div>
                </div>
              )}
            </CardContent>
          </Card>

          {/* Sección 3: Distribución (Puestos con Acceso) */}
          <Card className="bg-bg-primary border-border-default">
            <CardHeader>
              <CardTitle className="text-lg">
                3. Puestos con Acceso / Distribución ({puestosDistribucionIds.length} seleccionados)
              </CardTitle>
              <CardDescription>
                Define qué puestos podrán consultar el documento cuando sea distribuido.
              </CardDescription>
            </CardHeader>
            <CardContent className="space-y-3">
              <Input
                type="text"
                value={puestoSearch}
                onChange={(e) => setPuestoSearch(e.target.value)}
                placeholder="Filtrar puestos por nombre o departamento..."
                className="max-w-sm bg-bg-primary border-border-default"
              />
              <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-2 max-h-52 overflow-y-auto rounded-md border border-border-default bg-bg-secondary p-3">
                {filteredPuestos.map((p) => (
                  <label
                    key={p.IdPuesto}
                    className="flex items-center gap-2 text-xs text-text-primary cursor-pointer"
                  >
                    <input
                      type="checkbox"
                      checked={puestosDistribucionIds.includes(p.IdPuesto)}
                      onChange={() =>
                        toggleId(
                          puestosDistribucionIds,
                          p.IdPuesto,
                          setPuestosDistribucionIds
                        )
                      }
                      className="h-4 w-4 accent-primary-500"
                    />
                    <span className="truncate">{p.NombrePuesto}</span>
                  </label>
                ))}
              </div>
            </CardContent>
          </Card>

          {/* Sección 4: Ruta de Firmas */}
          <Card className="bg-bg-primary border-border-default">
            <CardHeader>
              <CardTitle className="text-lg">4. Ruta de Firmas Propuesta</CardTitle>
              <CardDescription>
                Asigna al menos un Elaborador y un Autorizador. Puedes añadir Revisores opcionales.
              </CardDescription>
            </CardHeader>
            <CardContent className="space-y-4">
              <div className="flex items-start gap-2.5 rounded-lg border border-primary-300 bg-primary-50 dark:bg-primary-900/20 dark:border-primary-800 p-3 text-xs text-text-primary">
                <Info className="h-4 w-4 text-primary-600 dark:text-primary-400 shrink-0 mt-0.5" />
                <span>
                  Las etapas de <strong>Revisión Forma</strong> (Rol 10)
                  {selectedTipoDoc && (selectedTipoDoc.IdRevisionTecnica ?? 0) > 0
                    ? " y Revisión Técnica (Rol 11, requerida por este Tipo de Documento)"
                    : ""}{" "}
                  se pre-asignarán automáticamente al registrar la solicitud y el Administrador
                  podrá confirmarlas o ajustarlas antes de aprobar.
                </span>
              </div>

              <div className="space-y-2.5">
                {firmas.map((f, idx) => (
                  <div key={idx} className="flex flex-wrap items-center gap-2">
                    <select
                      value={f.IdActividadFirma}
                      onChange={(e) => {
                        const next = [...firmas];
                        next[idx] = { ...next[idx], IdActividadFirma: Number(e.target.value) };
                        setFirmas(next);
                      }}
                      className="h-10 rounded-md border border-border-default bg-bg-primary px-3 text-sm text-text-primary"
                    >
                      <option value={ACTIVIDAD_FIRMA.ELABORACION}>1. Elaboración</option>
                      <option value={ACTIVIDAD_FIRMA.REVISION}>4. Revisión</option>
                      <option value={ACTIVIDAD_FIRMA.AUTORIZACION}>5. Autorización</option>
                    </select>

                    <select
                      value={f.IdEmpleado}
                      onChange={(e) => {
                        const next = [...firmas];
                        next[idx] = { ...next[idx], IdEmpleado: Number(e.target.value) };
                        setFirmas(next);
                      }}
                      className="h-10 flex-1 min-w-[220px] rounded-md border border-border-default bg-bg-primary px-3 text-sm text-text-primary"
                    >
                      <option value={0}>Selecciona participante...</option>
                      {catalogos.Empleados.map((emp) => (
                        <option key={emp.IdEmpleado} value={emp.IdEmpleado}>
                          {emp.NombreEmpleado}
                        </option>
                      ))}
                    </select>

                    <Button
                      type="button"
                      variant="ghost"
                      size="sm"
                      disabled={firmas.length <= 2}
                      onClick={() => setFirmas(firmas.filter((_, i) => i !== idx))}
                      className="text-error hover:text-error"
                    >
                      <Trash2 className="h-4 w-4" />
                    </Button>
                  </div>
                ))}
              </div>

              <Button
                type="button"
                variant="outline"
                size="sm"
                onClick={() =>
                  setFirmas([
                    ...firmas,
                    { IdActividadFirma: ACTIVIDAD_FIRMA.REVISION, IdEmpleado: 0 },
                  ])
                }
              >
                <Plus className="h-4 w-4 mr-1" />
                Agregar Participante
              </Button>
            </CardContent>
          </Card>
        </>
      ) : (
        /* Modificación / Inactivación / Remisión */
        <Card className="bg-bg-primary border-border-default">
          <CardHeader>
            <CardTitle className="text-lg">2. Selección de Documento Vigente</CardTitle>
            <CardDescription>
              Solo se muestran documentos en estatus Distribuido o Implementado.
            </CardDescription>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="space-y-1.5">
              <Label htmlFor="doc-existente">Documento *</Label>
              <select
                id="doc-existente"
                value={idDocumentoExistente}
                onChange={(e) => setIdDocumentoExistente(Number(e.target.value))}
                required
                className={selectClass}
              >
                <option value={0}>Selecciona un documento vigente...</option>
                {catalogos.DocumentosVigentes.map((d) => (
                  <option key={d.IdDocumento} value={d.IdDocumento}>
                    #{d.IdDocumento} — {d.NombreDocumento} (Rev. {d.RevisionDocumento} ·{" "}
                    {d.EstatusDocumentoNombre})
                  </option>
                ))}
              </select>
            </div>
          </CardContent>
        </Card>
      )}

      {/* Justificación / Observaciones */}
      <Card className="bg-bg-primary border-border-default">
        <CardHeader>
          <CardTitle className="text-lg">
            {tipoSolicitud === TIPO_SOLICITUD.NUEVO
              ? "5. Justificación / Observaciones"
              : "3. Justificación *"}
          </CardTitle>
          <CardDescription>
            {tipoSolicitud === TIPO_SOLICITUD.NUEVO
              ? "Agrega el contexto o motivo de la creación del documento."
              : "Describe obligatoriamente los cambios, motivo de baja o confirmación de vigencia."}
          </CardDescription>
        </CardHeader>
        <CardContent>
          <textarea
            rows={4}
            value={observacion}
            onChange={(e) => setObservacion(e.target.value)}
            required={tipoSolicitud !== TIPO_SOLICITUD.NUEVO}
            placeholder="Escribe aquí la justificación detallada..."
            className="w-full rounded-md border border-border-default bg-bg-primary p-3 text-sm text-text-primary focus:outline-none focus:ring-2 focus:ring-primary-500"
          />
        </CardContent>
      </Card>

      {/* Botones */}
      <div className="flex justify-end gap-3">
        <Button
          type="button"
          variant="outline"
          disabled={isPending}
          onClick={() => router.push("/icalidad/documentos/solicitudes")}
        >
          Cancelar
        </Button>
        <Button
          type="submit"
          disabled={isPending}
          className="bg-primary-500 hover:bg-primary-600 text-white"
        >
          {isPending ? "Enviando Solicitud..." : "Enviar Solicitud"}
        </Button>
      </div>
    </form>
  );
}
