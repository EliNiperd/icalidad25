import { describe, it, expect, vi } from "vitest";
import { buildMenuTree } from "@/lib/utils/menu-builder";
import type { RawMenuItem } from "@/lib/data/menu";

describe("buildMenuTree", () => {
  it("construye el árbol jerárquico y ordena recursivamente por 'orden'", () => {
    const flat: RawMenuItem[] = [
      { id: 1, nombre: "Root", icono: "", ruta: "", idPadre: 1, orden: 0 },
      { id: 20, nombre: "Poder Documental", icono: "FileText", ruta: "", idPadre: 1, orden: 2 },
      { id: 10, nombre: "Catálogos", icono: "Folder", ruta: "", idPadre: 1, orden: 1 },
      { id: 12, nombre: "Departamentos", icono: "Building2", ruta: "/icalidad/departamento", idPadre: 10, orden: 2 },
      { id: 11, nombre: "Gerencias", icono: "Briefcase", ruta: "/icalidad/gerencia", idPadre: 10, orden: 1 },
      { id: 21, nombre: "Solicitudes", icono: "ClipboardList", ruta: "/icalidad/documentos/solicitudes", idPadre: 20, orden: 1 },
    ];

    const tree = buildMenuTree(flat);

    // Root tiene idPadre === id, así que queda como nodo de primer nivel junto con sus hijos directos
    // Verificamos el ordenamiento y la anidación de Catálogos y Poder Documental
    const catalogos = tree.find((m) => m.id === 10);
    const poderDoc = tree.find((m) => m.id === 20);

    expect(catalogos).toBeDefined();
    expect(poderDoc).toBeDefined();
    expect(tree.indexOf(catalogos!)).toBeLessThan(tree.indexOf(poderDoc!));

    expect(catalogos!.subMenus?.map((s) => s.nombre)).toEqual([
      "Gerencias",
      "Departamentos",
    ]);
    expect(poderDoc!.subMenus?.map((s) => s.nombre)).toEqual(["Solicitudes"]);
  });

  it("retorna arreglo vacío cuando no hay elementos de menú", () => {
    expect(buildMenuTree([])).toEqual([]);
  });

  it("ignora elementos huérfanos sin fallar cuando su padre no existe", () => {
    const warnSpy = vi.spyOn(console, "warn").mockImplementation(() => {});
    const flat: RawMenuItem[] = [
      { id: 1, nombre: "Root", icono: "", ruta: "", idPadre: 1, orden: 0 },
      { id: 99, nombre: "Huérfano", icono: "Circle", ruta: "/x", idPadre: 999, orden: 1 },
    ];

    const tree = buildMenuTree(flat);

    expect(tree.find((m) => m.id === 99)).toBeUndefined();
    expect(warnSpy).toHaveBeenCalledTimes(1);
    warnSpy.mockRestore();
  });
});
