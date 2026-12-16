"use client";

import RaisedPanel from "../RaisedPanel";
import { Badge } from "@/components/ui/badge";
import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { useTranslations } from "next-intl";
import { DoorStairwell } from "lucide-react";
import InsetPanel from "../InsetPanel";
export type StaircaseDraft = {
  BuildingStaircaseId?: number;
  StaircaseCode: string;
  StaircaseName: string;
  StaircaseType: number;
  Description?: string;
  DisplayOrder: number;
  StartBuildingFloorId: number;
  EndBuildingFloorId: number;
};

export type StaircaseFloorOption = {
  buildingFloorId: number;
  floorNumber: number;
  floorCode: string;
  floorName: string;
  floorType: number;
};

export type StaircaseListProps = {
  type: number;
  staircases: StaircaseDraft[];
  setStaircases: React.Dispatch<React.SetStateAction<StaircaseDraft[]>>;
  floors: StaircaseFloorOption[];
};

export default function StaircaseList({
  type,
  staircases,
  setStaircases,
  floors,
}: StaircaseListProps) {
  const t = useTranslations("buildingStructure.staircase");

  const groupStaircases = staircases.filter(
    (staircase) => staircase.StaircaseType === type,
  );

  const groupInfo = {
    1301: {
      title: t("mainStaircase"),
    },
    1302: {
      title: t("emergencyStaircase"),
    },
    1303: {
      title: t("serviceStaircase"),
    },
  }[type];

  if (!groupInfo || groupStaircases.length === 0) return null;

  // ترتیب floors از صفحه اصلی دریافت شده و از پایین به بالا است.
  const sortedFloors = floors;

  const updateStaircase = (
    staircaseCode: string,
    changes: Partial<StaircaseDraft>,
  ) => {
    setStaircases((prev) =>
      prev.map((item) =>
        item.StaircaseCode === staircaseCode ? { ...item, ...changes } : item,
      ),
    );
  };

  const getAvailableEndFloors = (startFloorId: number) => {
    const startIndex = sortedFloors.findIndex(
      (floor) => floor.buildingFloorId === startFloorId,
    );

    if (startIndex === -1) return [];

    return sortedFloors.slice(startIndex);
  };

  return (
    <RaisedPanel className="min-w-0 flex-1 overflow-hidden p-0">
      {/* عنوان گروه */}
      <div className="flex items-center justify-between gap-2 border-b border-border px-4 py-3">
        <div className="flex items-center gap-2.5">
          <div className="flex size-9 items-center justify-center rounded-xl bg-primary/10 text-primary">
            <DoorStairwell className="size-5" />
          </div>

          <span className="text-sm font-semibold">{groupInfo.title}</span>
        </div>

        <Badge variant="secondary" className="tabular-nums">
          {groupStaircases.length}{" "}
          {groupStaircases.length < 2 ? t("staircase") : t("staircases")}
        </Badge>
      </div>

      {/* ردیف‌های راه‌پله */}
      <div className="space-y-3 p-3">
        {/* <div className="divide-y divide-border"> */}
        {groupStaircases.map((staircase, index) => (
          // <div
          //   key={staircase.BuildingStaircaseId ?? staircase.StaircaseCode}
          //   className="space-y-4 rounded-xl border border-border/60 bg-background/60 p-4"
          // >
          <InsetPanel
            key={staircase.BuildingStaircaseId ?? staircase.StaircaseCode}
            className="space-y-4 p-4"
          >
            {/* اطلاعات راه‌پله */}
            <div className="min-w-0 space-y-3">
              <div className="flex items-center justify-between gap-3 border-b border-border/60 pb-3">
                <div className="flex min-w-0 items-center gap-2.5">
                  <div className="flex size-8 shrink-0 items-center justify-center rounded-lg bg-primary/10 text-primary">
                    <DoorStairwell className="size-4" />
                  </div>

                  <span className="truncate text-sm font-bold">
                    {groupInfo.title} {index + 1}
                  </span>
                </div>

                <Badge
                  variant="secondary"
                  className="shrink-0 rounded-md bg-primary/20 px-2.5 py-1 font-mono text-xs font-semibold tabular-nums text-primary"
                >
                  {staircase.StaircaseCode}
                </Badge>
              </div>

              {/* نام و توضیحات */}
              <div className="grid grid-cols-1 gap-3">
                <div className="space-y-1.5">
                  <label className="text-xs font-medium">
                    {t("fields.name")}
                  </label>

                  <Input
                    value={staircase.StaircaseName}
                    onChange={(e) =>
                      updateStaircase(staircase.StaircaseCode, {
                        StaircaseName: e.target.value,
                      })
                    }
                    className="h-10"
                  />
                </div>

                <div className="space-y-1.5">
                  <label className="text-xs font-medium">
                    {t("fields.description")}
                  </label>

                  <Textarea
                    value={staircase.Description ?? ""}
                    onChange={(e) =>
                      updateStaircase(staircase.StaircaseCode, {
                        Description: e.target.value,
                      })
                    }
                    placeholder={t("fields.descriptionPlaceholder")}
                    rows={2}
                    className="min-h-10 resize-none"
                  />
                </div>
              </div>

              {/* طبقه شروع و پایان */}
              <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
                <div className="space-y-1.5">
                  <label className="text-xs font-medium">
                    {t("fields.startFloor")}
                  </label>

                  <Select
                    value={
                      staircase.StartBuildingFloorId
                        ? String(staircase.StartBuildingFloorId)
                        : ""
                    }
                    onValueChange={(value) => {
                      const newStartFloorId = Number(value);

                      const newStartIndex = sortedFloors.findIndex(
                        (floor) => floor.buildingFloorId === newStartFloorId,
                      );

                      const currentEndIndex = sortedFloors.findIndex(
                        (floor) =>
                          floor.buildingFloorId ===
                          staircase.EndBuildingFloorId,
                      );

                      const isEndFloorInvalid =
                        staircase.EndBuildingFloorId !== 0 &&
                        (currentEndIndex === -1 ||
                          currentEndIndex < newStartIndex);

                      updateStaircase(staircase.StaircaseCode, {
                        StartBuildingFloorId: newStartFloorId,
                        ...(isEndFloorInvalid ? { EndBuildingFloorId: 0 } : {}),
                      });
                    }}
                  >
                    <SelectTrigger className="h-10 w-full">
                      <SelectValue placeholder={t("fields.selectFloor")} />
                    </SelectTrigger>

                    <SelectContent>
                      {sortedFloors.map((floor) => (
                        <SelectItem
                          key={floor.buildingFloorId}
                          value={String(floor.buildingFloorId)}
                        >
                          {floor.floorCode} - {floor.floorName}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>

                <div className="space-y-1.5">
                  <label className="text-xs font-medium">
                    {t("fields.endFloor")}
                  </label>

                  <Select
                    disabled={
                      !staircase.StartBuildingFloorId || floors.length === 0
                    }
                    value={
                      staircase.EndBuildingFloorId
                        ? String(staircase.EndBuildingFloorId)
                        : ""
                    }
                    onValueChange={(value) =>
                      updateStaircase(staircase.StaircaseCode, {
                        EndBuildingFloorId: Number(value),
                      })
                    }
                  >
                    <SelectTrigger className="h-10 w-full">
                      <SelectValue placeholder={t("fields.selectFloor")} />
                    </SelectTrigger>

                    <SelectContent>
                      {getAvailableEndFloors(
                        staircase.StartBuildingFloorId,
                      ).map((floor) => (
                        <SelectItem
                          key={floor.buildingFloorId}
                          value={String(floor.buildingFloorId)}
                        >
                          {floor.floorCode} - {floor.floorName}
                        </SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>
              </div>
            </div>
          </InsetPanel>
        ))}
        {/* </div> */}
      </div>
    </RaisedPanel>
  );
}
