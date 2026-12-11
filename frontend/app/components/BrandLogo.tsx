import { useId } from "react";
import { cn } from "@/lib/utils";

interface BrandLogoProps {
  className?: string;
  iconClassName?: string;
  textClassName?: string;
  showSubtitle?: boolean;
  subtitle?: string;
  inverted?: boolean;
  compact?: boolean;
}

export function BrandLogo({
  className,
  iconClassName,
  textClassName,
  showSubtitle = false,
  subtitle = "Software Suite",
  inverted = false,
  compact = false,
}: BrandLogoProps) {
  const uid = useId().replace(/:/g, "");
  const shieldGradId = `ic-shield-${uid}`;
  const checkGradId = `ic-check-${uid}`;
  const iGradId = `ic-i-${uid}`;

  return (
    <div
      className={cn(
        "inline-flex items-center select-none",
        compact ? "justify-center" : "gap-2.5",
        className
      )}
    >
      <div
        className={cn(
          "flex size-10 shrink-0 items-center justify-center rounded-xl",
          inverted && "bg-white/10 p-1 ring-1 ring-white/20 backdrop-blur-sm",
          iconClassName
        )}
      >
        <svg
          viewBox="0 0 128 128"
          fill="none"
          xmlns="http://www.w3.org/2000/svg"
          className="size-full"
          aria-hidden="true"
        >
          <defs>
            <linearGradient
              id={shieldGradId}
              x1="16"
              y1="112"
              x2="112"
              y2="16"
              gradientUnits="userSpaceOnUse"
            >
              {inverted ? (
                <>
                  <stop offset="0%" stopColor="#7DD3FC" />
                  <stop offset="55%" stopColor="#22D3EE" />
                  <stop offset="100%" stopColor="#FFFFFF" />
                </>
              ) : (
                <>
                  <stop offset="0%" stopColor="#1A2E4C" />
                  <stop offset="52%" stopColor="#0E748B" />
                  <stop offset="100%" stopColor="#14C9CE" />
                </>
              )}
            </linearGradient>
            <linearGradient
              id={checkGradId}
              x1="34"
              y1="96"
              x2="118"
              y2="20"
              gradientUnits="userSpaceOnUse"
            >
              {inverted ? (
                <>
                  <stop offset="0%" stopColor="#E0F2FE" />
                  <stop offset="50%" stopColor="#5EEAD4" />
                  <stop offset="100%" stopColor="#FFFFFF" />
                </>
              ) : (
                <>
                  <stop offset="0%" stopColor="#1E3A5F" />
                  <stop offset="48%" stopColor="#0E8A9E" />
                  <stop offset="100%" stopColor="#18D4D8" />
                </>
              )}
            </linearGradient>
            <linearGradient
              id={iGradId}
              x1="60"
              y1="36"
              x2="68"
              y2="76"
              gradientUnits="userSpaceOnUse"
            >
              {inverted ? (
                <>
                  <stop offset="0%" stopColor="#FFFFFF" />
                  <stop offset="100%" stopColor="#CFFAFE" />
                </>
              ) : (
                <>
                  <stop offset="0%" stopColor="#1197A8" />
                  <stop offset="100%" stopColor="#1C3554" />
                </>
              )}
            </linearGradient>
          </defs>

          {/* Gear accent */}
          <path
            d="M72.5 24.2 L76.5 16.8 L83.2 19.6 L81.4 27.0 L85.8 29.2 L91.6 24.2 L96.6 29.4 L91.8 35.4 L88.8 36.2 C83.2 33.4 77.6 29.8 72.5 24.2 Z"
            fill={`url(#${shieldGradId})`}
          />

          {/* Shield */}
          <path
            d="M64 15 C52 25 36 30 22 32 C20.5 55 24.5 76 34.5 92.5 C43 106 54.5 114.5 64 119 C73.5 114.5 85 106 93.5 92.5 C101 80 105.5 64 106.5 47.5 L97.5 56 C95.8 70.5 91.2 82.8 84.5 92 C77.5 101.6 69.5 107.2 64 109.8 C58.5 107.2 50.5 101.6 43.5 92 C35 80.2 30.8 63 31.2 41 C43 38.6 54.5 34.2 64 26.5 C71.5 32.5 80.2 36.4 89.2 38.8 L96.5 31.8 C85.0 29.2 74 23.5 64 15 Z"
            fill={`url(#${shieldGradId})`}
          />

          {/* Network nodes */}
          <path
            d="M28.5 40 L42 49 L19.5 84.5 L42 99"
            stroke={`url(#${shieldGradId})`}
            strokeWidth="3.6"
            strokeLinecap="round"
            strokeLinejoin="round"
          />
          <circle cx="42" cy="49" r="5.8" fill={`url(#${shieldGradId})`} />
          <circle
            cx="19.5"
            cy="84.5"
            r="5.6"
            fill={inverted ? "#7DD3FC" : "#1A2E4C"}
          />

          {/* Letter "i" */}
          <circle cx="64" cy="44" r="6.8" fill={`url(#${iGradId})`} />
          <path
            d="M57.6 56.5 C57.6 55.2 58.6 54.2 59.9 54.2 H68.1 C69.4 54.2 70.4 55.2 70.4 56.5 V70.5 L64 77.2 L57.6 70.5 Z"
            fill={`url(#${iGradId})`}
          />

          {/* Checkmark */}
          <path
            d="M39.5 67.5 C44.5 66.2 49.5 68.5 54 73.2 L64 83.8 L102 41.5 C108.5 34.5 115.5 28.2 121.5 24.5 C117 31 111.5 39 105.5 47.5 L67.8 97.5 C65.8 100.1 62.2 100.1 60.2 97.5 L43.5 76.2 C41.5 73.6 39.8 70.6 39.5 67.5 Z"
            fill={`url(#${checkGradId})`}
          />
        </svg>
      </div>

      {!compact && (
        <div className="flex flex-col">
          <span
            className={cn(
              "text-xl font-bold tracking-tight leading-none",
              inverted ? "text-white" : "text-text-primary",
              textClassName
            )}
          >
            <span className={inverted ? "text-cyan-300" : "text-[#14C0C8]"}>i</span>
            Calidad
          </span>
          {showSubtitle && (
            <span
              className={cn(
                "mt-1 text-[10px] font-semibold uppercase tracking-[0.2em]",
                inverted ? "text-white/80" : "text-text-secondary"
              )}
            >
              {subtitle}
            </span>
          )}
        </div>
      )}
    </div>
  );
}
