"use client";

import { useState, useContext, useEffect, useRef } from "react";
import {
  getBuildingStructureStatus,
  type BuildingStructureStatus,
} from "@/lib/building/buildingStructureStatus";
import { AuthContext } from "@/context/AuthProvider";
import PageCard from "@/components/custom/PageCard";
import PageHeader from "@/components/custom/PageHeader";
import RaisedPanel from "@/components/custom/RaisedPanel";
import InsetPanel from "@/components/custom/InsetPanel";
import FloorList from "@/components/custom/building/FloorList";
import { FieldGroup, Field, FieldLabel } from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import { apiUrl } from "@/lib/api/config";
import {
  Accordion,
  AccordionContent,
  AccordionItem,
  AccordionTrigger,
} from "@/components/ui/accordion";

import { useTranslations, useLocale } from "next-intl";

import {
  Building2,
  Layers,
  Info,
  ArrowUpFromLine,
  ArrowDownToLine,
  Minus,
  Trash,
} from "lucide-react";

import {
  AlertDialog,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from "@/components/ui/alert-dialog";

import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import type { FloorDraft } from "@/components/custom/building/FloorList";
import { useSearchParams } from "next/navigation";
import { Skeleton } from "@/components/ui/skeleton";
import { toast } from "sonner";

type locale = "fa" | "en";

function FloorSkeleton() {
  return (
    <div className="mx-2 mb-2 flex min-h-0 flex-1 flex-col md:ms-0">
      <PageCard contentClassName="gap-y-4 p-5 md:p-8 lg:p-10">
        {/* عنوان صفحه */}
        <div className="mb-4 flex items-center justify-between gap-3">
          <div className="flex items-center gap-3">
            <Skeleton className="size-10 rounded-xl" />
            <div className="space-y-2">
              <Skeleton className="h-6 w-36" />
              <Skeleton className="h-4 w-52" />
            </div>
          </div>
          <Skeleton className="h-9 w-20 rounded-md" />
        </div>

        <InsetPanel className="space-y-7 p-4 md:p-6">
          {/* راهنمای شمارش طبقات */}
          <RaisedPanel className="space-y-4 p-4 md:p-5">
            <Skeleton className="h-5 w-40" />
            <Skeleton className="h-4 w-full" />
            <Skeleton className="h-4 w-3/4" />

            <div className="space-y-5 pt-2">
              {[1, 2, 3].map((item) => (
                <div key={item} className="flex items-start gap-3">
                  <Skeleton className="size-9 shrink-0 rounded-xl" />
                  <div className="flex-1 space-y-2">
                    <Skeleton className="h-4 w-28" />
                    <Skeleton className="h-4 w-full" />
                    <Skeleton className="h-4 w-2/3" />
                  </div>
                </div>
              ))}
            </div>
          </RaisedPanel>

          {/* تعداد طبقات */}
          <section className="space-y-5">
            <div className="space-y-2">
              <Skeleton className="h-5 w-36" />
              <Skeleton className="h-4 w-2/3" />
            </div>

            <div className="grid grid-cols-1 gap-4 md:grid-cols-3">
              {[1, 2, 3].map((item) => (
                <RaisedPanel key={item} className="space-y-3 p-4">
                  <Skeleton className="h-4 w-28" />
                  <Skeleton className="h-11 w-full rounded-md" />
                </RaisedPanel>
              ))}
            </div>

            {/* مجموع طبقات */}
            <div className="flex items-center justify-between rounded-xl border p-4">
              <div className="space-y-2">
                <Skeleton className="h-4 w-20" />
                <Skeleton className="h-3 w-36" />
              </div>
              <Skeleton className="h-11 w-16 rounded-lg" />
            </div>

            <Skeleton className="h-10 w-32 rounded-md" />
          </section>

          {/* فهرست طبقات */}
          <div className="flex flex-col gap-4 sm:flex-row">
            {[1, 2, 3].map((item) => (
              <RaisedPanel key={item} className="min-w-0 flex-1 space-y-4 p-4">
                <div className="flex items-center gap-2">
                  <Skeleton className="size-8 rounded-lg" />
                  <Skeleton className="h-5 w-24" />
                </div>

                {[1, 2, 3].map((floor) => (
                  <div key={floor} className="space-y-2">
                    <Skeleton className="h-3 w-20" />
                    <Skeleton className="h-10 w-full rounded-md" />
                  </div>
                ))}
              </RaisedPanel>
            ))}
          </div>
        </InsetPanel>

        {/* هشدار و ثبت */}
        <div className="space-y-3">
          <Skeleton className="h-24 w-full rounded-xl" />
          <div className="flex justify-end">
            <Skeleton className="h-10 w-36 rounded-md" />
          </div>
        </div>
      </PageCard>
    </div>
  );
}

export default function Floor() {
  const { token, isAuthReady } = useContext(AuthContext);
  const [floors, setFloors] = useState<FloorDraft[]>([]);
  const locale = useLocale() as locale;
  const searchParams = useSearchParams();
  const buildingId = searchParams.get("buildingId");
  const buildingName = searchParams.get("buildingName");
  const validBuildingId =
    buildingId !== null &&
    Number.isInteger(Number(buildingId)) &&
    Number(buildingId) > 0;

  const [structureStatus, setStructureStatus] =
    useState<BuildingStructureStatus | null>(null);

  const [isStatusLoading, setIsStatusLoading] = useState(true);
  const [statusError, setStatusError] = useState(false);

  const [isFloorsLoading, setIsFloorsLoading] = useState(false);
  const [floorsLoadError, setFloorsLoadError] = useState(false);

  const [refreshKey, setRefreshKey] = useState(0);
  //generate
  const floorsListRef = useRef<HTMLDivElement>(null);
  const [hasGenerated, setHasGenerated] = useState(false);
  //dic
  const t = useTranslations("buildingStructure.floor");
  // تعداد طبقات
  const [basementFloorCount, setBasementFloorCount] = useState("0");
  const [groundFloorCount, setGroundFloorCount] = useState("0");
  const [aboveGroundFloorCount, setAboveGroundFloorCount] = useState("0");
  const [saveDialogOpen, setSaveDialogOpen] = useState(false);
  const [isSaving, setIsSaving] = useState(false);

  useEffect(() => {
    if (!isAuthReady) return;

    if (!validBuildingId || !token) {
      setIsStatusLoading(false);
      setStatusError(true);
      return;
    }

    let isMounted = true;

    const loadStructureStatus = async () => {
      try {
        setIsStatusLoading(true);
        setStatusError(false);

        const status = await getBuildingStructureStatus(
          Number(buildingId),
          token,
        );

        if (isMounted) {
          setStructureStatus(status);
        }
      } catch (error) {
        console.error("Failed to load building structure status:", error);

        if (isMounted) {
          setStatusError(true);
        }
      } finally {
        if (isMounted) {
          setIsStatusLoading(false);
        }
      }
    };

    loadStructureStatus();

    return () => {
      isMounted = false;
    };
  }, [isAuthReady, token, buildingId, validBuildingId]);
  //وجود اطلاعات وابسته
  const hasDependentData =
    structureStatus !== null &&
    (structureStatus.unitsCount > 0 ||
      structureStatus.elevatorsCount > 0 ||
      structureStatus.staircasesCount > 0);

  const hasExistingFloors =
    structureStatus !== null && structureStatus.floorsCount > 0;

  useEffect(() => {
    if (
      !isAuthReady ||
      isStatusLoading ||
      statusError ||
      !hasExistingFloors ||
      !validBuildingId ||
      !token
    ) {
      return;
    }

    const controller = new AbortController();

    const loadFloors = async () => {
      try {
        setIsFloorsLoading(true);
        setFloorsLoadError(false);

        const response = await fetch(
          apiUrl(`/api/BuildingFloors?BuildingId=${buildingId}&IsActive=true`),
          {
            method: "GET",
            credentials: "include",
            headers: {
              Authorization: `Bearer ${token}`,
            },
            signal: controller.signal,
          },
        );

        const result = await response.json();

        if (!response.ok || result.success === false) {
          throw new Error(result.message || "Failed to load floors");
        }

        if (!Array.isArray(result.data)) {
          throw new Error("Invalid floors response");
        }

        const loadedFloors: FloorDraft[] = result.data.map((floor: any) => ({
          buildingFloorId: floor.buildingFloorId,
          floorNumber: floor.floorNumber,
          floorCode: floor.floorCode,
          floorName: floor.floorName,
          floorNameEn: floor.floorNameEn,
          floorType: floor.floorType,
          maxUnits: floor.maxUnits,
        }));

        // مرتب‌سازی طبقات:
        // زیرزمین: B-1، B-2، B-3
        // همکف: بر اساس شماره
        // طبقات بالاتر: 1، 2، 3، ...
        loadedFloors.sort((a, b) => {
          if (a.floorType !== b.floorType) {
            return a.floorType - b.floorType;
          }

          if (a.floorType === 1801) {
            return b.floorNumber - a.floorNumber;
          }

          return a.floorNumber - b.floorNumber;
        });

        setFloors(loadedFloors);

        setBasementFloorCount(
          String(loadedFloors.filter((f) => f.floorType === 1801).length),
        );

        setGroundFloorCount(
          String(loadedFloors.filter((f) => f.floorType === 1802).length),
        );

        setAboveGroundFloorCount(
          String(loadedFloors.filter((f) => f.floorType === 1803).length),
        );
      } catch (error) {
        if (error instanceof Error && error.name === "AbortError") {
          return;
        }

        console.error("Failed to load floors:", error);
        setFloorsLoadError(true);
      } finally {
        if (!controller.signal.aborted) {
          setIsFloorsLoading(false);
        }
      }
    };

    loadFloors();

    return () => {
      controller.abort();
    };
  }, [
    isAuthReady,
    isStatusLoading,
    statusError,
    hasExistingFloors,
    validBuildingId,
    buildingId,
    token,
    refreshKey,
  ]);

  useEffect(() => {
    if (!hasGenerated) return;

    floorsListRef.current?.scrollIntoView({
      behavior: "smooth",
      block: "start",
    });

    const timeoutId = window.setTimeout(() => {
      setHasGenerated(false);
    }, 2500);

    return () => window.clearTimeout(timeoutId);
  }, [hasGenerated, floors]);

  // محاسبه مجموع طبقات
  const totalFloors =
    (Number(basementFloorCount) || 0) +
    (Number(groundFloorCount) || 0) +
    (Number(aboveGroundFloorCount) || 0);
  //generate
  const handleGenerate = () => {
    const basementFloors = [];
    const groundFloors = [];
    const aboveGroundFloors = [];

    if (Number(basementFloorCount) > 0) {
      if (Number(basementFloorCount) === 1) {
        basementFloors.push({
          floorNumber: -1,
          floorCode: "B",
          floorName: "زیرزمین ",
          floorNameEn: "basement ",
          floorType: 1801,
        });
      } else {
        for (let i = -1; i >= Number(basementFloorCount) * -1; i--) {
          basementFloors.push({
            floorNumber: i,
            floorCode: "B-" + Math.abs(i).toString(),
            floorName: "زیرزمین " + Math.abs(i).toString(),
            floorNameEn: "basement " + Math.abs(i).toString(),
            floorType: 1801,
          });
        }
      }
    }

    if (Number(groundFloorCount) > 0) {
      if (Number(groundFloorCount) === 1) {
        groundFloors.push({
          floorNumber: 0,
          floorCode: "G",
          floorName: "همکف ",
          floorNameEn: "ground ",
          floorType: 1802,
        });
      } else {
        for (let i = 0; i < Number(groundFloorCount); i++) {
          groundFloors.push({
            floorNumber: i,
            floorCode: "G-" + i.toString(),
            floorName: "همکف " + i.toString(),
            floorNameEn: "ground " + i.toString(),
            floorType: 1802,
          });
        }
      }
    }

    if (Number(aboveGroundFloorCount) > 0) {
      if (Number(aboveGroundFloorCount) === 1) {
        aboveGroundFloors.push({
          // floorNumber: groundFloors.length,
          floorNumber: 1,
          floorCode: "F",
          floorName: "طبقه ",
          floorNameEn: "floor ",
          floorType: 1803,
        });
      } else {
        // let i = groundFloors.length;
        for (let i = 1; i <= Number(aboveGroundFloorCount); i++) {
          aboveGroundFloors.push({
            floorNumber: i,
            floorCode: "F-" + i.toString(),
            floorName: "طبقه " + i.toString(),
            floorNameEn: "floor " + i.toString(),
            floorType: 1803,
          });
        }
      }
    }

    const generatedFloors = [
      ...basementFloors,
      ...groundFloors,
      ...aboveGroundFloors,
    ];

    setFloors(generatedFloors);
    setHasGenerated(true);
  };

  const handleConfirmSave = async () => {
    if (!validBuildingId || !token) {
      console.error("Invalid buildingId or missing token");
      return;
    }

    try {
      setIsSaving(true);

      // پاسخ API را می‌خوانیم و خطاهای احتمالی را بررسی می‌کنیم.
      const readApiResponse = async (response: Response) => {
        const responseText = await response.text();

        let result = null;

        try {
          result = responseText ? JSON.parse(responseText) : null;
        } catch {
          throw new Error("Invalid API response");
        }

        if (!response.ok || result?.success === false) {
          throw new Error(
            result?.message || `API request failed: ${response.status}`,
          );
        }

        return result;
      };

      // مرحله اول: بررسی مجدد وضعیت ساختمان
      const latestStatus = await getBuildingStructureStatus(
        Number(buildingId),
        token,
      );

      const stillHasDependentData =
        latestStatus.unitsCount > 0 ||
        latestStatus.elevatorsCount > 0 ||
        latestStatus.staircasesCount > 0;

      // --------------------------------------------------
      // حالت اول: ساختمان دارای اطلاعات وابسته است.
      // فقط نام فارسی طبقات را تغییر می‌دهیم.
      // --------------------------------------------------
      if (stillHasDependentData) {
        for (const floor of floors) {
          if (!floor.buildingFloorId) {
            throw new Error("Missing buildingFloorId");
          }

          const response = await fetch(
            apiUrl(`/api/BuildingFloors/${floor.buildingFloorId}`),
            {
              method: "PUT",
              credentials: "include",
              headers: {
                "Content-Type": "application/json",
                Authorization: `Bearer ${token}`,
              },
              body: JSON.stringify({
                floorType: floor.floorType,
                floorNumber: floor.floorNumber,
                floorCode: floor.floorCode,
                floorName: floor.floorName,
                floorNameEn: floor.floorNameEn,
                maxUnits: floor.maxUnits ?? 0,
              }),
            },
          );

          await readApiResponse(response);
        }

        console.log("Floor names updated successfully.");
      } else {
        // --------------------------------------------------
        // حالت دوم: ساختمان اطلاعات وابسته ندارد.
        // ابتدا Configuration را POST یا PUT می‌کنیم.
        // --------------------------------------------------

        const configGetResponse = await fetch(
          apiUrl(
            `/api/BuildingConfigurations?BuildingId=${buildingId}&IsActive=true`,
          ),
          {
            method: "GET",
            credentials: "include",
            headers: {
              Authorization: `Bearer ${token}`,
            },
          },
        );

        const configResult = await readApiResponse(configGetResponse);

        const existingConfiguration = Array.isArray(configResult.data)
          ? configResult.data[0]
          : null;

        // مقادیر تنظیمات موجود را حفظ می‌کنیم.
        const configurationData = {
          basementFloorCount: Number(basementFloorCount),
          groundFloorCount: Number(groundFloorCount),
          aboveGroundFloorCount: Number(aboveGroundFloorCount),
          staircaseCount: existingConfiguration?.staircaseCount ?? 0,
          elevatorCount: existingConfiguration?.elevatorCount ?? 0,
          defaultUnitsPerFloor:
            existingConfiguration?.defaultUnitsPerFloor ?? 1,
          floorNamingType: existingConfiguration?.floorNamingType ?? 1501,
          floorNumberStart: existingConfiguration?.floorNumberStart ?? 0,
          unitNamingType: existingConfiguration?.unitNamingType ?? 1401,
          unitNumberPattern: existingConfiguration?.unitNumberPattern ?? 1702,
          unitLetterStart:
            existingConfiguration?.unitLetterStart?.trim() || "s",
          unitLetterEnd: existingConfiguration?.unitLetterEnd?.trim() || "s",
          isUnitNumberUnique: existingConfiguration?.isUnitNumberUnique ?? true,
          resetUnitNumberPerFloor:
            existingConfiguration?.resetUnitNumberPerFloor ?? true,
          allowExceedFloorCapacity:
            existingConfiguration?.allowExceedFloorCapacity ?? true,
        };

        // اگر Configuration وجود داشته باشد PUT وگرنه POST
        const configResponse = existingConfiguration
          ? await fetch(
              apiUrl(
                `/api/BuildingConfigurations/${existingConfiguration.buildingConfigurationId}`,
              ),
              {
                method: "PUT",
                credentials: "include",
                headers: {
                  "Content-Type": "application/json",
                  Authorization: `Bearer ${token}`,
                },
                body: JSON.stringify(configurationData),
              },
            )
          : await fetch(apiUrl("/api/BuildingConfigurations"), {
              method: "POST",
              credentials: "include",
              headers: {
                "Content-Type": "application/json",
                Authorization: `Bearer ${token}`,
              },
              body: JSON.stringify({
                buildingId: Number(buildingId),
                ...configurationData,
              }),
            });

        await readApiResponse(configResponse);

        // اگر قبلاً طبقه‌ای وجود داشته، ابتدا حذف می‌کنیم.
        if (latestStatus.floorsCount > 0) {
          const deleteResponse = await fetch(
            apiUrl(
              `/api/BuildingFloors/by-building/${buildingId}?isAcceptor=false`,
            ),
            {
              method: "DELETE",
              credentials: "include",
              headers: {
                Authorization: `Bearer ${token}`,
              },
            },
          );

          await readApiResponse(deleteResponse);
        }

        // سپس طبقات جدید را ثبت می‌کنیم.
        const items = floors.map((floor) => ({
          buildingFloorId: 0,
          buildingId: Number(buildingId),
          floorNumber: floor.floorNumber,
          floorCode: floor.floorCode,
          floorType: floor.floorType,
          floorName: floor.floorName,
          floorNameEn: floor.floorNameEn,
          maxUnits: floor.maxUnits ?? configurationData.defaultUnitsPerFloor,
          isActive: true,
        }));
        console.log("Bulk Save Items:", items);
        const bulkResponse = await fetch(
          apiUrl("/api/BuildingFloors/bulk-save"),
          {
            method: "POST",
            credentials: "include",
            headers: {
              "Content-Type": "application/json",
              Authorization: `Bearer ${token}`,
            },
            body: JSON.stringify({ items }),
          },
        );

        await readApiResponse(bulkResponse);

        console.log("Building configuration and floors saved successfully.");
      }
      // نمایش پیام موفقیت پس از ثبت موفق اطلاعات در API
      toast.success(t("saveSuccess"));
      setSaveDialogOpen(false);

      // دریافت وضعیت جدید ساختمان
      try {
        const updatedStatus = await getBuildingStructureStatus(
          Number(buildingId),
          token,
        );

        setStructureStatus(updatedStatus);
      } catch (refreshError) {
        console.error("Failed to refresh building status:", refreshError);
      } finally {
        // بارگذاری مجدد طبقات
        setRefreshKey((prev) => prev + 1);
      }
    } catch (error) {
      console.error("Floor save error:", error);
      toast.error(t("saveError"));
    } finally {
      setIsSaving(false);
    }
  };

  if (
    !isAuthReady ||
    isStatusLoading ||
    (hasExistingFloors && isFloorsLoading)
  ) {
    return <FloorSkeleton />;
  }

  return (
    <div className="mx-2 mb-2 flex min-h-0 flex-1 flex-col md:ms-0">
      <PageCard contentClassName="gap-y-4 p-5 md:p-8 lg:p-10">
        <PageHeader
          title={t("title")}
          description={
            buildingName ? (
              <>
                <span>{t("description")}</span>
                <span className="block mt-1 font-semibold text-foreground">
                  {locale === "fa" ? "ساختمان:" : "Building:"} {buildingName}
                </span>
              </>
            ) : (
              t("description")
            )
          }
          icon={<Layers className="size-5" />}
          backHref={`/${locale}/building/structure?buildingId=${buildingId}`}
          backLabel={t("backTobuildingStructure")}
          className="mb-4"
        />

        <InsetPanel className="space-y-7 p-4 md:p-6">
          {!isStatusLoading && !statusError && !hasDependentData && (
            <>
              {/* راهنمای شمارش طبقات */}
              <RaisedPanel className="p-4 md:p-5">
                <Accordion type="single" collapsible className="w-full">
                  <AccordionItem value="floor-guide" className="border-b-0">
                    <AccordionTrigger className="py-2 text-sm font-semibold text-[hsl(var(--brand-accent))] hover:no-underline">
                      <span className="flex items-center gap-2">
                        <Info className="size-4" />
                        {t("guide.title")}
                      </span>
                    </AccordionTrigger>

                    <AccordionContent className="pt-4">
                      <p className="mb-5 text-sm leading-7 text-muted-foreground">
                        {t("guide.intro")}
                      </p>

                      {/* زیرزمین */}
                      <div className="mb-5 flex items-start gap-3">
                        <div className="flex size-9 shrink-0 items-center justify-center rounded-xl bg-primary/10 text-primary">
                          <ArrowDownToLine className="size-5" />
                        </div>

                        <div className="flex-1 space-y-1">
                          <p className="text-sm font-semibold text-foreground">
                            {t("guide.basement.title")}
                          </p>
                          <p className="text-sm leading-7 text-muted-foreground">
                            {t("guide.basement.description")}
                          </p>
                        </div>
                      </div>

                      {/* همکف */}
                      <div className="mb-5 flex items-start gap-3">
                        <div className="flex size-9 shrink-0 items-center justify-center rounded-xl bg-primary/10 text-primary">
                          <Minus className="size-5" />
                        </div>

                        <div className="flex-1 space-y-1">
                          <p className="text-sm font-semibold text-foreground">
                            {t("guide.ground.title")}
                          </p>
                          <p className="text-sm leading-7 text-muted-foreground">
                            {t("guide.ground.description")}
                          </p>
                        </div>
                      </div>

                      {/* بالاتر از همکف */}
                      <div className="flex items-start gap-3">
                        <div className="flex size-9 shrink-0 items-center justify-center rounded-xl bg-primary/10 text-primary">
                          <ArrowUpFromLine className="size-5" />
                        </div>

                        <div className="flex-1 space-y-1">
                          <p className="text-sm font-semibold text-foreground">
                            {t("guide.aboveGround.title")}
                          </p>
                          <p className="text-sm leading-7 text-muted-foreground">
                            {t("guide.aboveGround.description")}
                          </p>
                        </div>
                      </div>
                    </AccordionContent>
                  </AccordionItem>
                </Accordion>
              </RaisedPanel>

              {/* تعداد طبقات */}
              <section className="space-y-5">
                <div>
                  <h3 className="text-base font-semibold">
                    {t("CountSubTitle")}
                  </h3>

                  <p className="mt-1 text-sm leading-6 text-muted-foreground">
                    {t("CountSubDescription")}
                  </p>
                </div>

                <FieldGroup className="grid grid-cols-1 gap-4 md:grid-cols-3">
                  {/* تعداد زیرزمین */}
                  <RaisedPanel className="p-4">
                    <Field className="gap-2">
                      <FieldLabel htmlFor="basementFloorCount">
                        {t("basementFloorCount")}
                      </FieldLabel>

                      <Input
                        id="basementFloorCount"
                        name="basementFloorCount"
                        type="number"
                        min={0}
                        step={1}
                        placeholder="0"
                        value={basementFloorCount}
                        onChange={(e) => setBasementFloorCount(e.target.value)}
                        className="h-11 text-base font-semibold"
                      />
                    </Field>
                  </RaisedPanel>

                  {/* تعداد همکف */}
                  <RaisedPanel className="p-4">
                    <Field className="gap-2">
                      <FieldLabel htmlFor="groundFloorCount">
                        {t("groundFloorCount")}
                      </FieldLabel>

                      <Input
                        id="groundFloorCount"
                        name="groundFloorCount"
                        type="number"
                        min={0}
                        step={1}
                        max={1}
                        placeholder="0"
                        value={groundFloorCount}
                        onChange={(e) =>
                          setGroundFloorCount(
                            Number(e.target.value) > 1 ? "1" : e.target.value,
                          )
                        }
                        className="h-11 text-base font-semibold"
                      />
                    </Field>
                  </RaisedPanel>

                  {/* تعداد طبقات بالاتر از همکف */}
                  <RaisedPanel className="p-4">
                    <Field className="gap-2">
                      <FieldLabel htmlFor="aboveGroundFloorCount">
                        {t("aboveGroundFloorCount")}
                      </FieldLabel>

                      <Input
                        id="aboveGroundFloorCount"
                        name="aboveGroundFloorCount"
                        type="number"
                        min={0}
                        step={1}
                        placeholder="0"
                        value={aboveGroundFloorCount}
                        onChange={(e) =>
                          setAboveGroundFloorCount(e.target.value)
                        }
                        className="h-11 text-base font-semibold"
                      />
                    </Field>
                  </RaisedPanel>
                </FieldGroup>

                {/* مجموع طبقات */}
                <div className="flex items-center justify-between gap-4 rounded-xl border border-primary/15 bg-primary/5 px-4 py-4">
                  <div>
                    <p className="text-sm font-semibold">{t("total")}</p>

                    <p className="mt-1 text-xs text-muted-foreground">
                      {t("totalDescription")}
                    </p>
                  </div>

                  <div className="flex min-w-16 items-center justify-center rounded-lg bg-background px-4 py-2 text-xl font-bold tabular-nums text-primary shadow-sm">
                    {totalFloors}
                  </div>
                </div>
                <Button onClick={handleGenerate} className="primary-action">
                  {t("actions.generate")}
                </Button>
              </section>
            </>
          )}

          {/* وضعیت بارگذاری و خطا */}
          {isStatusLoading && (
            <p className="py-4 text-center text-sm text-muted-foreground">
              {t("loadStatus.loading")}
            </p>
          )}

          {statusError && (
            <p className="rounded-lg border border-destructive/20 bg-destructive/5 p-4 text-sm text-destructive">
              {t("loadStatus.error")}
            </p>
          )}

          {isFloorsLoading && (
            <p className="py-4 text-center text-sm text-muted-foreground">
              {t("loadFloors.loading")}
            </p>
          )}

          {floorsLoadError && (
            <p className="rounded-lg border border-destructive/20 bg-destructive/5 p-4 text-sm text-destructive">
              {t("loadFloors.error")}
            </p>
          )}

          {/* لیست طبقات */}
          {!isStatusLoading &&
            !statusError &&
            !isFloorsLoading &&
            !floorsLoadError &&
            floors.length > 0 && (
              <div
                ref={floorsListRef}
                className={`scroll-mt-24 rounded-xl transition-all duration-500 ${
                  hasGenerated
                    ? "bg-primary/[0.03] p-3 ring-2 ring-primary/40"
                    : ""
                }`}
              >
                {hasGenerated && (
                  <p className="mb-3 text-sm font-medium text-primary">
                    {t("generateSuccess")}
                  </p>
                )}

                <div className="flex flex-col justify-between gap-4 sm:flex-row">
                  <FloorList
                    type={1801}
                    floors={floors}
                    setFloors={setFloors}
                  />

                  <FloorList
                    type={1802}
                    floors={floors}
                    setFloors={setFloors}
                  />

                  <FloorList
                    type={1803}
                    floors={floors}
                    setFloors={setFloors}
                  />
                </div>
              </div>
            )}
        </InsetPanel>

        {!isStatusLoading &&
          !statusError &&
          !isFloorsLoading &&
          !floorsLoadError &&
          floors.length > 0 && (
            <>
              {/* هشدار و ثبت */}
              <div className="mt-5 space-y-3 rounded-xl border border-amber-500/25 bg-amber-500/[0.06] p-4">
                <div className="flex items-start gap-3">
                  <Info className="mt-0.5 size-5 shrink-0 text-amber-600" />

                  <div className="space-y-1">
                    <p className="text-sm font-semibold">
                      {t("saveWarning.title")}
                    </p>

                    <p className="text-sm leading-7 text-muted-foreground">
                      {t("saveWarning.description")}
                    </p>
                  </div>
                </div>
              </div>

              <div className="flex justify-end">
                <Button
                  type="button"
                  className="primary-action min-w-36"
                  onClick={() => setSaveDialogOpen(true)}
                  disabled={isSaving}
                >
                  {t("actions.save")}
                </Button>
              </div>

              {/* تأیید ثبت */}
              <AlertDialog
                open={saveDialogOpen}
                onOpenChange={(open) => {
                  if (!isSaving) setSaveDialogOpen(open);
                }}
              >
                <AlertDialogContent>
                  <AlertDialogHeader>
                    <AlertDialogTitle>
                      {t("saveConfirm.title")}
                    </AlertDialogTitle>

                    <AlertDialogDescription>
                      {t("saveConfirm.description")}
                    </AlertDialogDescription>
                  </AlertDialogHeader>

                  <AlertDialogFooter>
                    <AlertDialogCancel disabled={isSaving}>
                      {t("saveConfirm.cancel")}
                    </AlertDialogCancel>

                    <Button
                      type="button"
                      onClick={handleConfirmSave}
                      disabled={isSaving}
                    >
                      {isSaving
                        ? t("saveConfirm.saving")
                        : t("saveConfirm.confirm")}
                    </Button>
                  </AlertDialogFooter>
                </AlertDialogContent>
              </AlertDialog>
            </>
          )}
      </PageCard>
    </div>
  );
}
