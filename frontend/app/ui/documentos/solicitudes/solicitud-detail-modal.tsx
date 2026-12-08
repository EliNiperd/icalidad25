"use client";

import { useEffect, useState, useTransition } from "react";
import { toast } from "sonner";
import {
  ACTIVIDAD_FIRMA,
  ESTATUS_SOLICITUD,
  EmpleadoFirmaOption,
  SolicitudDetail,
  SolicitudFirmaInput,
  TIPO_SOLICITUD,
} from "@/lib/schemas/solicitud";
import {
  approveSolicitud,
  getSolicitudById,
  rejectSolicitud,
} from "@/lib/data/solicitudes";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Button } from "@/components/ui/button";
import { Label } from "@/components/ui/label";
import { EstatusSolicitudBadge, TipoSolicitudBadge } from "./status-badges";
import { CheckCircle2, Edit3, Plus, Trash2, XCircle } from "lucide-react";

interface SolicitudDetailModalProps {
  solicitudId: number | null;
  open: boolean;
  onOpenChange: (open: boolean) => void;
  mode: "user" | "admin";
  empleados?: EmpleadoFirmaOption[];
  onActionSuccess?: () => void;
}

const ACTIVIDAD_OPTIONS = [
  { id: ACTIVIDAD_FIRMA.ELABORACION, label: "1. Elaboración" },
  { id: ACTIVIDAD_FIRMA.REVISION_FORMA, label: "2. Revisión Forma" },
  { id: ACTIVIDAD_FIRMA.REVISION_TECNICA, label: "3. Revisión Técnica" },
  { id: ACTIVIDAD_FIRMA.REVISION, label: "4. Revisión" },
  { id: ACTIVIDAD_FIRMA.AUTORIZACION, label: "5. Autorización" },
];

export function SolicitudDetailModal({
  solicitudId,
  open,
  onOpenChange,
  mode,
  empleados = [],
  onActionSuccess,
}: SolicitudDetailModalProps) {
  const [detail, setDetail] = useState<SolicitudDetail | null>(null);
  const [loading, setLoading] = useState(false);
  const [isPending, startTransition] = useTransition();

  // Admin: rechazo
  const [showRejectBox, setShowRejectBox] = useState(false);
  const [motivoRechazo, setMotivoRechazo] = useState("");

  // Admin: ajuste opcional de ruta de firmas (enfoque híbrido)
  const [editingFirmas, setEditingFirmas] = useState(false);
  const [firmasEdit, setFirmasEdit] = useState<SolicitudFirmaInput[]>([]);

  useEffect(() => {
    if (!open || !solicitudId) {
      setDetail(null);
      setShowRejectBox(false);
      setMotivoRechazo("");
      setEditingFirmas(false);
      setFirmasEdit([]);
      return;
    }

    let cancelled = false;
    setLoading(true);
    getSolicitudById(solicitudId)
      .then((res) => {
        if (cancelled) return;
        setDetail(res);
        if (res?.FirmasPropuestas) {
          setFirmasEdit(
            res.FirmasPropuestas.map((f) => ({
              IdActividadFirma: f.IdActividadFirma,
              IdEmpleado: f.IdEmpleado,
            }))
          );
        }
      })
      .finally(() => {
        if (!cancelled) setLoading(false);
      });

    return () => {
      cancelled = true;
    };
  }, [open, solicitudId]);

  const canDecide =
    mode === "admin" &&
    detail != null &&
    detail.IdEstatusSolicitud === ESTATUS_SOLICITUD.PROCESO;

  const canEditFirmas =
    canDecide &&
    (detail.IdTipoSolicitud === TIPO_SOLICITUD.NUEVO ||
      detail.IdTipoSolicitud === TIPO_SOLICITUD.MODIFICACION);

  const handleApprove = () => {
    if (!detail) return;
    startTransition(async () => {
      const payload =
        editingFirmas && firmasEdit.length > 0
          ? { FirmasAjustadas: firmasEdit }
          : undefined;
      const res = await approveSolicitud(detail.IdSolicitud, payload);
      if (res.Resultado > 0) {
        toast.success(res.Mensaje);
        onOpenChange(false);
        onActionSuccess?.();
      } else {
        toast.error(res.Mensaje);
      }
    });
  };

  const handleReject = () => {
    if (!detail) return;
    if (!motivoRechazo.trim()) {
      toast.error("El motivo de rechazo es obligatorio.");
      return;
    }

    startTransition(async () => {
      const res = await rejectSolicitud(detail.IdSolicitud, motivoRechazo.trim());
      if (res.Resultado > 0) {
        toast.success(res.Mensaje);
        onOpenChange(false);
        onActionSuccess?.();
      } else {
        toast.error(res.Mensaje);
      }
    });
  };

  const formatDate = (value?: string | null) => {
    if (!value) return "—";
    const d = new Date(value);
    return Number.isNaN(d.getTime()) ? value : d.toLocaleDateString("es-MX");
  };

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="max-w-3xl max-h-[88vh] overflow-y-auto bg-bg-primary border-border-default">
        <DialogHeader>
          <DialogTitle className="flex flex-wrap items-center gap-2 text-xl text-text-primary">
            <span>{detail ? `Solicitud ${detail.Folio}` : "Detalle de Solicitud"}</span>
            {detail && (
              <>
                <TipoSolicitudBadge
                  idTipo={detail.IdTipoSolicitud}
                  label={detail.TipoSolicitudNombre}
                />
                <EstatusSolicitudBadge
                  idEstatus={detail.IdEstatusSolicitud}
                  label={detail.EstatusSolicitudNombre}
                />
              </>
            )}
          </DialogTitle>
          <DialogDescription className="text-text-secondary">
            {detail?.NombreDocumento || "Cargando información de la solicitud..."}
          </DialogDescription>
        </DialogHeader>

        {loading && (
          <div className="py-10 text-center text-sm text-text-secondary">
            Cargando detalle de la solicitud...
          </div>
        )}

        {!loading && !detail && (
          <div className="py-10 text-center text-sm text-error">
            No se pudo cargar el detalle de la solicitud.
          </div>
        )}

        {!loading && detail && (
          <div className="space-y-5 text-sm">
            {/* Datos generales */}
            <div className="grid grid-cols-1 md:grid-cols-2 gap-3 rounded-lg border border-border-default bg-bg-secondary p-4">
              <div>
                <span className="text-xs text-text-secondary block">Solicitante</span>
                <span className="font-medium text-text-primary">{detail.SolicitanteNombre}</span>
              </div>
              <div>
                <span className="text-xs text-text-secondary block">Fecha de Solicitud</span>
                <span className="font-medium text-text-primary">{formatDate(detail.FechaAlta)}</span>
              </div>
              {detail.TipoDocumentoNombre && (
                <div>
                  <span className="text-xs text-text-secondary block">Tipo de Documento</span>
                  <span className="font-medium text-text-primary">{detail.TipoDocumentoNombre}</span>
                </div>
              )}
              {detail.NormativaNombre && (
                <div>
                  <span className="text-xs text-text-secondary block">Normativa</span>
                  <span className="font-medium text-text-primary">{detail.NormativaNombre}</span>
                </div>
              )}
              {detail.DepartamentoNombre && (
                <div>
                  <span className="text-xs text-text-secondary block">Departamento</span>
                  <span className="font-medium text-text-primary">{detail.DepartamentoNombre}</span>
                </div>
              )}
              {detail.FormatoArchivoNombre && (
                <div>
                  <span className="text-xs text-text-secondary block">Formato de Archivo</span>
                  <span className="font-medium text-text-primary">{detail.FormatoArchivoNombre}</span>
                </div>
              )}
              {detail.EmpleadoResponsableNombre && (
                <div>
                  <span className="text-xs text-text-secondary block">Responsable</span>
                  <span className="font-medium text-text-primary">
                    {detail.EmpleadoResponsableNombre}
                    {detail.PuestoResponsableNombre ? ` (${detail.PuestoResponsableNombre})` : ""}
                  </span>
                </div>
              )}
              <div>
                <span className="text-xs text-text-secondary block">Revisión</span>
                <span className="font-medium text-text-primary">Rev. {detail.Revision}</span>
              </div>
              {detail.CodigoManual && (
                <div>
                  <span className="text-xs text-text-secondary block">Código Manual</span>
                  <span className="font-medium text-text-primary">{detail.CodigoManual}</span>
                </div>
              )}
              {detail.AutorizadorNombre && (
                <div>
                  <span className="text-xs text-text-secondary block">Atendida por</span>
                  <span className="font-medium text-text-primary">
                    {detail.AutorizadorNombre} ({formatDate(detail.FechaAutorizacion)})
                  </span>
                </div>
              )}
            </div>

            {/* Observación del solicitante */}
            {detail.Observacion && (
              <div className="rounded-lg border border-border-default bg-bg-secondary p-4">
                <span className="text-xs font-semibold uppercase tracking-wide text-text-secondary block mb-1">
                  Justificación / Observaciones
                </span>
                <p className="text-text-primary whitespace-pre-wrap">{detail.Observacion}</p>
              </div>
            )}

            {/* Motivo de rechazo si aplica */}
            {detail.MotivoRechazo && (
              <div className="rounded-lg border border-error/40 bg-error/10 p-4">
                <span className="text-xs font-semibold uppercase tracking-wide text-error block mb-1">
                  Motivo de Rechazo
                </span>
                <p className="text-text-primary whitespace-pre-wrap">{detail.MotivoRechazo}</p>
              </div>
            )}

            {/* Puestos de distribución */}
            {detail.PuestosDistribucion.length > 0 && (
              <div className="rounded-lg border border-border-default bg-bg-secondary p-4">
                <span className="text-xs font-semibold uppercase tracking-wide text-text-secondary block mb-2">
                  Puestos con Acceso / Distribución ({detail.PuestosDistribucion.length})
                </span>
                <div className="flex flex-wrap gap-2">
                  {detail.PuestosDistribucion.map((p) => (
                    <span
                      key={p.IdPuesto}
                      className="rounded-md border border-border-default bg-bg-primary px-2.5 py-1 text-xs text-text-primary"
                    >
                      {p.NombrePuesto}
                    </span>
                  ))}
                </div>
              </div>
            )}

            {/* Ruta de firmas */}
            {(detail.FirmasPropuestas.length > 0 || canEditFirmas) && (
              <div className="rounded-lg border border-border-default bg-bg-secondary p-4 space-y-3">
                <div className="flex items-center justify-between">
                  <span className="text-xs font-semibold uppercase tracking-wide text-text-secondary">
                    Ruta de Firmas Propuesta
                  </span>
                  {canEditFirmas && empleados.length > 0 && (
                    <Button
                      type="button"
                      variant="outline"
                      size="sm"
                      onClick={() => setEditingFirmas((prev) => !prev)}
                    >
                      <Edit3 className="h-3.5 w-3.5 mr-1.5" />
                      {editingFirmas ? "Cancelar ajuste" : "Ajustar firmantes antes de aprobar"}
                    </Button>
                  )}
                </div>

                {!editingFirmas ? (
                  <ol className="space-y-2">
                    {detail.FirmasPropuestas.map((f, idx) => (
                      <li
                        key={`${f.IdPropuestaFirma}-${idx}`}
                        className="flex items-center justify-between rounded-md border border-border-default bg-bg-primary px-3 py-2"
                      >
                        <span className="font-medium text-text-primary">
                          {idx + 1}. {f.ActividadFirmaNombre}
                        </span>
                        <span className="text-text-secondary">{f.NombreEmpleado}</span>
                      </li>
                    ))}
                  </ol>
                ) : (
                  <div className="space-y-2">
                    {firmasEdit.map((row, idx) => (
                      <div key={idx} className="flex flex-wrap items-center gap-2">
                        <select
                          value={row.IdActividadFirma}
                          onChange={(e) => {
                            const next = [...firmasEdit];
                            next[idx] = { ...next[idx], IdActividadFirma: Number(e.target.value) };
                            setFirmasEdit(next);
                          }}
                          className="h-9 rounded-md border border-border-default bg-bg-primary px-2.5 text-sm text-text-primary"
                        >
                          {ACTIVIDAD_OPTIONS.map((opt) => (
                            <option key={opt.id} value={opt.id}>
                              {opt.label}
                            </option>
                          ))}
                        </select>
                        <select
                          value={row.IdEmpleado}
                          onChange={(e) => {
                            const next = [...firmasEdit];
                            next[idx] = { ...next[idx], IdEmpleado: Number(e.target.value) };
                            setFirmasEdit(next);
                          }}
                          className="h-9 flex-1 min-w-[200px] rounded-md border border-border-default bg-bg-primary px-2.5 text-sm text-text-primary"
                        >
                          <option value={0}>Selecciona empleado...</option>
                          {empleados.map((emp) => (
                            <option key={emp.IdEmpleado} value={emp.IdEmpleado}>
                              {emp.NombreEmpleado}
                            </option>
                          ))}
                        </select>
                        <Button
                          type="button"
                          variant="ghost"
                          size="sm"
                          onClick={() =>
                            setFirmasEdit(firmasEdit.filter((_, i) => i !== idx))
                          }
                          className="text-error hover:text-error"
                        >
                          <Trash2 className="h-4 w-4" />
                        </Button>
                      </div>
                    ))}
                    <Button
                      type="button"
                      variant="outline"
                      size="sm"
                      onClick={() =>
                        setFirmasEdit([
                          ...firmasEdit,
                          { IdActividadFirma: ACTIVIDAD_FIRMA.REVISION, IdEmpleado: 0 },
                        ])
                      }
                    >
                      <Plus className="h-3.5 w-3.5 mr-1" />
                      Agregar firmante
                    </Button>
                  </div>
                )}
              </div>
            )}

            {/* Zona de rechazo (Admin) */}
            {canDecide && showRejectBox && (
              <div className="rounded-lg border border-error/40 bg-error/5 p-4 space-y-2">
                <Label htmlFor="motivo-rechazo" className="text-error font-semibold">
                  Motivo de Rechazo *
                </Label>
                <textarea
                  id="motivo-rechazo"
                  rows={3}
                  maxLength={1000}
                  value={motivoRechazo}
                  onChange={(e) => setMotivoRechazo(e.target.value)}
                  placeholder="Describe claramente por qué se rechaza esta solicitud..."
                  className="w-full rounded-md border border-border-default bg-bg-primary p-2.5 text-sm text-text-primary focus:outline-none focus:ring-2 focus:ring-error"
                />
                <div className="flex justify-end gap-2">
                  <Button
                    type="button"
                    variant="outline"
                    size="sm"
                    disabled={isPending}
                    onClick={() => setShowRejectBox(false)}
                  >
                    Cancelar
                  </Button>
                  <Button
                    type="button"
                    size="sm"
                    disabled={isPending}
                    onClick={handleReject}
                    className="bg-error hover:bg-error/90 text-white"
                  >
                    {isPending ? "Rechazando..." : "Confirmar Rechazo"}
                  </Button>
                </div>
              </div>
            )}

            {/* Botonera de decisión (Admin) */}
            {canDecide && !showRejectBox && (
              <div className="flex flex-wrap justify-end gap-3 pt-2 border-t border-border-default">
                <Button
                  type="button"
                  variant="outline"
                  disabled={isPending}
                  onClick={() => setShowRejectBox(true)}
                  className="border-error/50 text-error hover:bg-error/10"
                >
                  <XCircle className="h-4 w-4 mr-1.5" />
                  Rechazar Solicitud
                </Button>
                <Button
                  type="button"
                  disabled={isPending}
                  onClick={handleApprove}
                  className="bg-primary-500 hover:bg-primary-600 text-white"
                >
                  <CheckCircle2 className="h-4 w-4 mr-1.5" />
                  {isPending
                    ? "Aprobando..."
                    : editingFirmas
                      ? "Aprobar con Firmantes Ajustados"
                      : "Aprobar Solicitud"}
                </Button>
              </div>
            )}
          </div>
        )}
      </DialogContent>
    </Dialog>
  );
}
