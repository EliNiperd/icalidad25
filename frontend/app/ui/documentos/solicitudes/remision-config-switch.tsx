"use client";

import { useState, useTransition } from "react";
import { toast } from "sonner";
import { updateConfiguracionDocumento } from "@/lib/data/solicitudes";
import { Settings2 } from "lucide-react";

interface RemisionConfigSwitchProps {
  initialAutoAprobar: boolean;
}

export function RemisionConfigSwitch({
  initialAutoAprobar,
}: RemisionConfigSwitchProps) {
  const [enabled, setEnabled] = useState(initialAutoAprobar);
  const [isPending, startTransition] = useTransition();

  const handleToggle = () => {
    const nextValue = !enabled;
    setEnabled(nextValue);

    startTransition(async () => {
      const res = await updateConfiguracionDocumento(nextValue);
      if (res.ok) {
        toast.success(res.mensaje);
      } else {
        setEnabled(!nextValue);
        toast.error(res.mensaje);
      }
    });
  };

  return (
    <div className="flex items-center gap-3 rounded-lg border border-border-default bg-bg-primary px-3.5 py-2 shadow-sm">
      <Settings2 className="h-4 w-4 text-primary-500 shrink-0" />
      <div className="flex flex-col">
        <span className="text-xs font-semibold text-text-primary">
          Auto-aprobar Remisiones
        </span>
        <span className="text-[11px] text-text-secondary">
          {enabled
            ? "Se aprueban al crearse"
            : "Requieren aprobación Admin"}
        </span>
      </div>
      <button
        type="button"
        role="switch"
        aria-checked={enabled}
        disabled={isPending}
        onClick={handleToggle}
        className={`relative inline-flex h-6 w-11 shrink-0 cursor-pointer rounded-full border-2 border-transparent transition-colors focus:outline-none focus:ring-2 focus:ring-primary-500 disabled:opacity-50 ${
          enabled ? "bg-primary-500" : "bg-border-default"
        }`}
      >
        <span
          className={`pointer-events-none inline-block h-5 w-5 transform rounded-full bg-white shadow transition ${
            enabled ? "translate-x-5" : "translate-x-0"
          }`}
        />
      </button>
    </div>
  );
}
