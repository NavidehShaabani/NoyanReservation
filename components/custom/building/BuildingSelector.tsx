"use client";

import type { BuildingDraft } from "./SingleBuildingFields";
import { useTranslations } from "next-intl";
import { Building2, Check } from "lucide-react";

type BuildingSelectorProps = {
  buildings: BuildingDraft[];
  selectedBuildingId: number | null;
  onChange: (buildingId: number) => void;
};

export default function BuildingSelector({
  buildings,
  selectedBuildingId,
  onChange,
}: BuildingSelectorProps) {
  const t = useTranslations("buildingStructure");

  return (
    <div className="space-y-4 rounded-2xl border border-border/80 bg-muted/30 p-5 sm:p-6">
      <div className="space-y-1">
        <h3 className="text-base font-semibold">
          {t("buildingSelector.title")}
        </h3>
        <p className="text-sm leading-6 text-muted-foreground">
          {t("buildingSelector.description")}
        </p>
      </div>

      <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 lg:grid-cols-3">
        {buildings.map((building) => {
          const isSelected = building.buildingId === selectedBuildingId;

          return (
            <button
              key={building.buildingId}
              type="button"
              onClick={() => onChange(building.buildingId!)}
              aria-pressed={isSelected}
              className={`
                flex min-h-20 items-center gap-3 rounded-xl border p-4
                text-start transition-all duration-200
                focus-visible:outline-none focus-visible:ring-2
                focus-visible:ring-ring focus-visible:ring-offset-2
                ${
                  isSelected
                    ? "border-primary/60 bg-primary/[0.07] text-foreground"
                    : "border-border/70 bg-background hover:border-primary/40 hover:bg-muted/40"
                }
              `}
            >
              <span
                className={`
                  flex size-11 shrink-0 items-center justify-center
                  rounded-xl transition-colors
                  ${
                    isSelected
                      ? "bg-primary/15 text-primary"
                      : "bg-muted text-muted-foreground"
                  }
                `}
              >
                <Building2 className="size-5" />
              </span>

              <span className="min-w-0 flex-1">
                <span className="block truncate text-sm font-semibold">
                  {building.buildingName || "—"}
                </span>
                {/* <span className="mt-1 block text-xs text-muted-foreground">
                  {t("buildingSelector.buildingLabel")}
                </span> */}
              </span>

              <span
                className={`
                  flex size-5 shrink-0 items-center justify-center
                  rounded-full border transition-colors
                  ${
                    isSelected
                      ? "border-primary bg-primary text-primary-foreground"
                      : "border-muted-foreground/30"
                  }
                `}
              >
                {isSelected && <Check className="size-3.5" />}
              </span>
            </button>
          );
        })}
      </div>
    </div>
  );
}
