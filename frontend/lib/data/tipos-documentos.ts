"use server";

import { apiFetch } from "@/lib/api-client";
import { TipoDocumento, TipoDocumentoFormData } from "@/lib/schemas/tipo-documento";
import { revalidatePath } from "next/cache";

export interface TipoDocumentoSimple {
  IdTipoDocumento: number;
  ClaveTipoDocumento: string;
  NombreTipoDocumento: string;
  IdEstatusTipoDocumento: boolean;
}

interface PagedTiposDocumentosResponse {
  Items: TipoDocumento[];
  TotalRecords: number;
  TotalPages: number;
  PageNumber: number;
  PageSize: number;
}

export interface TipoDocumentoResult {
  Resultado: number;
  Mensaje: string;
  IdTipoDocumento?: number;
}

export async function getTiposDocumentosList(): Promise<TipoDocumentoSimple[]> {
  try {
    const data = await apiFetch<TipoDocumentoSimple[]>("/documentos/tipos/list");
    return data || [];
  } catch (error) {
    console.error("Failed to fetch tipos documentos list:", error);
    return [];
  }
}

export async function getTiposDocumentos(
  query: string,
  currentPage: number,
  pageSize: number,
  sortBy: string,
  sortOrder: "asc" | "desc"
): Promise<{ tiposDocumentos: TipoDocumento[]; totalPages: number; totalRecords: number }> {
  try {
    const params = new URLSearchParams({
      query: query || "",
      pageNumber: currentPage.toString(),
      pageSize: pageSize.toString(),
      sortBy: sortBy || "NombreTipoDocumento",
      sortOrder: (sortOrder || "asc").toUpperCase(),
    });

    const data = await apiFetch<PagedTiposDocumentosResponse>(
      `/documentos/tipos?${params.toString()}`
    );

    return {
      tiposDocumentos: data?.Items || [],
      totalPages: data?.TotalPages || 1,
      totalRecords: data?.TotalRecords || 0,
    };
  } catch (error) {
    console.error("Failed to fetch tipos documentos:", error);
    return { tiposDocumentos: [], totalPages: 1, totalRecords: 0 };
  }
}

export async function getTipoDocumentoById(id: number): Promise<TipoDocumento | null> {
  try {
    const data = await apiFetch<TipoDocumento>(`/documentos/tipos/${id}`);
    return data || null;
  } catch (error) {
    console.error(`Failed to fetch tipo documento ${id}:`, error);
    return null;
  }
}

export async function createTipoDocumento(
  formData: TipoDocumentoFormData
): Promise<TipoDocumentoResult> {
  try {
    const result = await apiFetch<TipoDocumentoResult>("/documentos/tipos", {
      method: "POST",
      body: JSON.stringify(formData),
    });

    if (result.Resultado > 0) {
      revalidatePath("/icalidad/documentos/tipos");
    }

    return result;
  } catch (error: unknown) {
    const message = error instanceof Error ? error.message : "Error al crear tipo de documento.";
    return { Resultado: -1, Mensaje: message };
  }
}

export async function updateTipoDocumento(
  id: number,
  formData: TipoDocumentoFormData
): Promise<TipoDocumentoResult> {
  try {
    const result = await apiFetch<TipoDocumentoResult>(`/documentos/tipos/${id}`, {
      method: "PUT",
      body: JSON.stringify(formData),
    });

    if (result.Resultado > 0) {
      revalidatePath("/icalidad/documentos/tipos");
      revalidatePath(`/icalidad/documentos/tipos/${id}/edit`);
    }

    return result;
  } catch (error: unknown) {
    const message =
      error instanceof Error ? error.message : "Error al actualizar tipo de documento.";
    return { Resultado: -1, Mensaje: message };
  }
}

export async function deleteTipoDocumento(id: number): Promise<TipoDocumentoResult> {
  try {
    const result = await apiFetch<TipoDocumentoResult>(`/documentos/tipos/${id}`, {
      method: "DELETE",
    });

    if (result.Resultado > 0) {
      revalidatePath("/icalidad/documentos/tipos");
    }

    return result;
  } catch (error: unknown) {
    const message =
      error instanceof Error ? error.message : "Error al eliminar tipo de documento.";
    return { Resultado: -1, Mensaje: message };
  }
}
