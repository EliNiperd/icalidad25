"use server";

import { apiFetch } from "@/lib/api-client";
import {
  ApproveSolicitudPayload,
  ConfiguracionDocumento,
  CreateSolicitudPayload,
  SolicitudCatalogos,
  SolicitudDetail,
  SolicitudListItem,
  SolicitudResult,
} from "@/lib/schemas/solicitud";
import { revalidatePath } from "next/cache";

interface PagedSolicitudesResponse {
  Items: SolicitudListItem[];
  TotalRecords: number;
  TotalPages: number;
  PageNumber: number;
  PageSize: number;
}

export interface SolicitudesPageData {
  solicitudes: SolicitudListItem[];
  totalPages: number;
  totalRecords: number;
  forbidden?: boolean;
  errorMessage?: string;
}

async function fetchSolicitudesPaged(
  endpoint: string,
  query: string,
  idTipoSolicitud: number | undefined,
  idEstatusSolicitud: number | undefined,
  currentPage: number,
  pageSize: number,
  sortBy: string,
  sortOrder: "asc" | "desc"
): Promise<SolicitudesPageData> {
  try {
    const params = new URLSearchParams({
      query: query || "",
      pageNumber: currentPage.toString(),
      pageSize: pageSize.toString(),
      sortBy: sortBy || "FechaAlta",
      sortOrder: (sortOrder || "desc").toUpperCase(),
    });

    if (idTipoSolicitud && idTipoSolicitud > 0) {
      params.set("idTipoSolicitud", idTipoSolicitud.toString());
    }
    if (idEstatusSolicitud && idEstatusSolicitud > 0) {
      params.set("idEstatusSolicitud", idEstatusSolicitud.toString());
    }

    const data = await apiFetch<PagedSolicitudesResponse>(
      `${endpoint}?${params.toString()}`
    );

    return {
      solicitudes: data?.Items || [],
      totalPages: data?.TotalPages || 1,
      totalRecords: data?.TotalRecords || 0,
    };
  } catch (error: unknown) {
    const message = error instanceof Error ? error.message : "Error al cargar solicitudes.";
    const isForbidden =
      message.includes("403") ||
      message.toLowerCase().includes("permiso") ||
      message.toLowerCase().includes("rol");
    console.error(`Failed to fetch ${endpoint}:`, error);
    return {
      solicitudes: [],
      totalPages: 1,
      totalRecords: 0,
      forbidden: isForbidden,
      errorMessage: message,
    };
  }
}

export async function getMisSolicitudes(
  query: string,
  idTipoSolicitud: number | undefined,
  idEstatusSolicitud: number | undefined,
  currentPage: number,
  pageSize: number,
  sortBy: string,
  sortOrder: "asc" | "desc"
): Promise<SolicitudesPageData> {
  return fetchSolicitudesPaged(
    "/documentos/solicitudes/mis",
    query,
    idTipoSolicitud,
    idEstatusSolicitud,
    currentPage,
    pageSize,
    sortBy,
    sortOrder
  );
}

export async function getAdminSolicitudes(
  query: string,
  idTipoSolicitud: number | undefined,
  idEstatusSolicitud: number | undefined,
  currentPage: number,
  pageSize: number,
  sortBy: string,
  sortOrder: "asc" | "desc"
): Promise<SolicitudesPageData> {
  return fetchSolicitudesPaged(
    "/documentos/solicitudes/admin",
    query,
    idTipoSolicitud,
    idEstatusSolicitud,
    currentPage,
    pageSize,
    sortBy,
    sortOrder
  );
}

export async function getSolicitudById(id: number): Promise<SolicitudDetail | null> {
  try {
    const data = await apiFetch<SolicitudDetail>(`/documentos/solicitudes/${id}`);
    return data || null;
  } catch (error) {
    console.error(`Failed to fetch solicitud ${id}:`, error);
    return null;
  }
}

export async function getSolicitudCatalogos(): Promise<SolicitudCatalogos | null> {
  try {
    const data = await apiFetch<SolicitudCatalogos>("/documentos/solicitudes/catalogos");
    return data || null;
  } catch (error) {
    console.error("Failed to fetch solicitud catalogos:", error);
    return null;
  }
}

export async function createSolicitud(
  payload: CreateSolicitudPayload
): Promise<SolicitudResult> {
  try {
    const result = await apiFetch<SolicitudResult>("/documentos/solicitudes", {
      method: "POST",
      body: JSON.stringify(payload),
    });

    if (result.Resultado > 0) {
      revalidatePath("/icalidad/documentos/solicitudes");
      revalidatePath("/icalidad/documentos/solicitudes/admin");
    }

    return result;
  } catch (error: unknown) {
    const message = error instanceof Error ? error.message : "Error al crear la solicitud.";
    return { Resultado: -1, Mensaje: message };
  }
}

export async function approveSolicitud(
  id: number,
  payload?: ApproveSolicitudPayload
): Promise<SolicitudResult> {
  try {
    const result = await apiFetch<SolicitudResult>(
      `/documentos/solicitudes/${id}/aprobar`,
      {
        method: "POST",
        body: JSON.stringify(payload || {}),
      }
    );

    if (result.Resultado > 0) {
      revalidatePath("/icalidad/documentos/solicitudes/admin");
      revalidatePath("/icalidad/documentos/solicitudes");
    }

    return result;
  } catch (error: unknown) {
    const message = error instanceof Error ? error.message : "Error al aprobar la solicitud.";
    return { Resultado: -1, Mensaje: message };
  }
}

export async function rejectSolicitud(
  id: number,
  motivoRechazo: string
): Promise<SolicitudResult> {
  try {
    const result = await apiFetch<SolicitudResult>(
      `/documentos/solicitudes/${id}/rechazar`,
      {
        method: "POST",
        body: JSON.stringify({ MotivoRechazo: motivoRechazo }),
      }
    );

    if (result.Resultado > 0) {
      revalidatePath("/icalidad/documentos/solicitudes/admin");
      revalidatePath("/icalidad/documentos/solicitudes");
    }

    return result;
  } catch (error: unknown) {
    const message = error instanceof Error ? error.message : "Error al rechazar la solicitud.";
    return { Resultado: -1, Mensaje: message };
  }
}

export async function getConfiguracionDocumento(): Promise<ConfiguracionDocumento | null> {
  try {
    return await apiFetch<ConfiguracionDocumento>("/documentos/solicitudes/configuracion");
  } catch (error) {
    console.error("Failed to fetch configuracion documento:", error);
    return null;
  }
}

export async function updateConfiguracionDocumento(
  autoAprobarRemision: boolean
): Promise<{ ok: boolean; data?: ConfiguracionDocumento; mensaje: string }> {
  try {
    const data = await apiFetch<ConfiguracionDocumento>(
      "/documentos/solicitudes/configuracion",
      {
        method: "PUT",
        body: JSON.stringify({ AutoAprobarRemision: autoAprobarRemision }),
      }
    );
    revalidatePath("/icalidad/documentos/solicitudes/admin");
    return {
      ok: true,
      data,
      mensaje: autoAprobarRemision
        ? "Auto-aprobación de Remisión activada."
        : "Auto-aprobación de Remisión desactivada (requiere aprobación del Administrador).",
    };
  } catch (error: unknown) {
    const message =
      error instanceof Error ? error.message : "Error al actualizar la configuración.";
    return { ok: false, mensaje: message };
  }
}
