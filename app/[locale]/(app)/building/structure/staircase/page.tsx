"use client";

import { useState, useContext, useEffect, useRef } from "react";
import { apiUrl } from "@/lib/api/config";
import { AuthContext } from "@/context/AuthProvider";
import { Skeleton } from "@/components/ui/skeleton";
import PageCard from "@/components/custom/PageCard";
import PageHeader from "@/components/custom/PageHeader";
import { useTranslations, useLocale } from "next-intl";
import { useSearchParams } from "next/navigation";
import { DoorStairwell, Info } from "lucide-react";
import InsetPanel from "@/components/custom/InsetPanel";
import RaisedPanel from "@/components/custom/RaisedPanel";
import { Input } from "@/components/ui/input";
import { FieldGroup, Field, FieldLabel } from "@/components/ui/field";
import { Button } from "@/components/ui/button";
import {
  getBuildingStructureStatus,
  type BuildingStructureStatus,
} from "@/lib/building/buildingStructureStatus";
import StaircaseList, {
  type StaircaseDraft,
  type StaircaseFloorOption,
} from "@/components/custom/building/StaircaseList";
import {
  AlertDialog,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from "@/components/ui/alert-dialog";

import { toast } from "sonner";
type locale = "fa" | "en";

function StaircaseSkeleton() {
  return (
    <PageCard>
      <div className="space-y-6">
        {/* Header */}
        <div className="flex items-center gap-3">
          <Skeleton className="h-10 w-10 rounded-xl" />
          <div className="space-y-2">
            <Skeleton className="h-5 w-40" />
            <Skeleton className="h-4 w-56" />
          </div>
        </div>

        {/* Staircase counts */}
        <InsetPanel className="space-y-4">
          <Skeleton className="h-5 w-40" />

          <div className="grid gap-4 sm:grid-cols-3">
            {Array.from({ length: 3 }).map((_, index) => (
              <div key={index} className="space-y-2">
                <Skeleton className="h-4 w-28" />
                <Skeleton className="h-10 w-full" />
              </div>
            ))}
          </div>

          <Skeleton className="h-10 w-32" />
        </InsetPanel>

        {/* Staircase list */}
        <div className="space-y-4">
          <Skeleton className="h-5 w-36" />

          {Array.from({ length: 2 }).map((_, index) => (
            <RaisedPanel key={index} className="space-y-4">
              <Skeleton className="h-5 w-32" />

              <div className="grid gap-4 sm:grid-cols-2">
                {Array.from({ length: 4 }).map((_, fieldIndex) => (
                  <div key={fieldIndex} className="space-y-2">
                    <Skeleton className="h-4 w-24" />
                    <Skeleton className="h-10 w-full" />
                  </div>
                ))}
              </div>
            </RaisedPanel>
          ))}
        </div>

        {/* Save area */}
        <Skeleton className="h-16 w-full rounded-xl" />
        <div className="flex justify-end">
          <Skeleton className="h-10 w-28" />
        </div>
      </div>
    </PageCard>
  );
}

export default function Staircase() {
  const locale = useLocale() as locale;
  const t = useTranslations("buildingStructure.staircase");

  const { token, isAuthReady } = useContext(AuthContext);

  // ========================================
  // Parameters & Authentication
  // ========================================

  const searchParams = useSearchParams();
  const buildingId = searchParams.get("buildingId");
  const buildingName = searchParams.get("buildingName");

  const validBuildingId =
    buildingId !== null &&
    Number.isInteger(Number(buildingId)) &&
    Number(buildingId) > 0;

  // ========================================
  // State: Structure Status
  // ========================================

  const [structureStatus, setStructureStatus] =
    useState<BuildingStructureStatus | null>(null);

  const [isStatusLoading, setIsStatusLoading] = useState(true);
  const [statusError, setStatusError] = useState(false);

  const hasDependentData =
    structureStatus !== null &&
    (structureStatus.unitsCount > 0 || structureStatus.elevatorsCount > 0);

  const hasExistingStaircases =
    structureStatus !== null && structureStatus.staircasesCount > 0;

  const hasExistingFloors =
    structureStatus !== null && structureStatus.floorsCount > 0;

  // ========================================
  // State: Floors
  // ========================================

  const [floors, setFloors] = useState<StaircaseFloorOption[]>([]);
  const [isFloorsLoading, setIsFloorsLoading] = useState(false);
  const [floorsLoadError, setFloorsLoadError] = useState(false);

  // ========================================
  // State: Staircases
  // ========================================

  const [staircase, setStaircases] = useState<StaircaseDraft[]>([]);
  const [isStaircasesLoading, setIsStaircasesLoading] = useState(false);
  const [staircasesLoadError, setStaircasesLoadError] = useState(false);

  // ========================================
  // State: Generation & UI
  // ========================================

  const [mainStaircaseCount, setMainStaircaseCount] = useState("0");
  const [emergencyStaircaseCount, setEmergencyStaircaseCount] = useState("0");
  const [serviceStaircaseCount, setServiceStaircaseCount] = useState("0");

  const [hasGenerated, setHasGenerated] = useState(false);
  const staircasesListRef = useRef<HTMLDivElement>(null);

  const [saveDialogOpen, setSaveDialogOpen] = useState(false);
  const [isSaving, setIsSaving] = useState(false);

  // ========================================
  // Load Structure Status
  // ========================================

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

  // ========================================
  // Load Floors
  // ========================================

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

    let isMounted = true;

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
          },
        );

        const result = await response.json();

        if (!response.ok || result.success === false) {
          throw new Error(result.message || "Failed to load floors");
        }

        if (!Array.isArray(result.data)) {
          throw new Error("Invalid floors response");
        }

        const loadedFloors: StaircaseFloorOption[] = result.data.map(
          (floor: any) => ({
            buildingFloorId: floor.buildingFloorId,
            floorNumber: floor.floorNumber,
            floorCode: floor.floorCode,
            floorName: floor.floorName,
            floorType: floor.floorType,
          }),
        );

        loadedFloors.sort((a, b) => {
          if (a.floorType !== b.floorType) {
            return a.floorType - b.floorType;
          }

          if (a.floorType === 1801) {
            return b.floorNumber - a.floorNumber;
          }

          return a.floorNumber - b.floorNumber;
        });

        if (isMounted) {
          setFloors(loadedFloors);
        }
      } catch (error) {
        console.error("Failed to load floors:", error);

        if (isMounted) {
          setFloorsLoadError(true);
        }
      } finally {
        if (isMounted) {
          setIsFloorsLoading(false);
        }
      }
    };

    loadFloors();

    return () => {
      isMounted = false;
    };
  }, [
    isAuthReady,
    isStatusLoading,
    statusError,
    hasExistingFloors,
    validBuildingId,
    buildingId,
    token,
  ]);

  // ========================================
  // Load Existing Staircases
  // ========================================

  useEffect(() => {
    if (
      !isAuthReady ||
      !token ||
      !validBuildingId ||
      floors.length === 0 ||
      !hasExistingStaircases
    ) {
      return;
    }

    let isMounted = true;

    const loadStaircases = async () => {
      try {
        setIsStaircasesLoading(true);
        setStaircasesLoadError(false);

        // مرحله اول: دریافت اطلاعات راه‌پله‌ها
        const staircasesResponse = await fetch(
          apiUrl(
            `/api/BuildingStaircases?BuildingId=${buildingId}&IsActive=true`,
          ),
          {
            method: "GET",
            credentials: "include",
            headers: {
              Authorization: `Bearer ${token}`,
            },
          },
        );

        const staircasesResult = await staircasesResponse.json();

        console.log("Staircases API status:", staircasesResponse.status);
        console.log("Staircases API result:", staircasesResult);

        if (!staircasesResponse.ok || staircasesResult.success !== true) {
          throw new Error(
            staircasesResult.message || "Failed to load staircases",
          );
        }

        // مرحله دوم: دریافت ارتباط راه‌پله‌ها با طبقات
        const relationshipsResponse = await fetch(
          apiUrl(
            `/api/BuildingFloorStaircases?BuildingId=${buildingId}&IsActive=true`,
          ),
          {
            method: "GET",
            credentials: "include",
            headers: {
              Authorization: `Bearer ${token}`,
            },
          },
        );

        const relationshipsResult = await relationshipsResponse.json();

        console.log(
          "Staircase relationships API status:",
          relationshipsResponse.status,
        );
        console.log("Staircase relationships API result:", relationshipsResult);

        if (!relationshipsResponse.ok || relationshipsResult.success !== true) {
          throw new Error(
            relationshipsResult.message ||
              "Failed to load staircase relationships",
          );
        }

        // مرحله سوم: ساخت اطلاعات قابل استفاده در فرم
        const loadedStaircases: StaircaseDraft[] = staircasesResult.data.map(
          (item: any) => {
            const linkedFloorIds = relationshipsResult.data
              .filter(
                (relation: any) =>
                  relation.BuildingStaircaseId === item.BuildingStaircaseId,
              )
              .map((relation: any) => relation.BuildingFloorId);

            const linkedFloors = floors.filter((floor) =>
              linkedFloorIds.includes(floor.buildingFloorId),
            );

            return {
              BuildingStaircaseId: item.BuildingStaircaseId,
              StaircaseCode: item.StaircaseCode,
              StaircaseName: item.StaircaseName,
              StaircaseType: item.StaircaseType,
              Description: item.Description ?? "",
              DisplayOrder: item.DisplayOrder,
              StartBuildingFloorId: linkedFloors[0]?.buildingFloorId ?? 0,
              EndBuildingFloorId:
                linkedFloors[linkedFloors.length - 1]?.buildingFloorId ?? 0,
            };
          },
        );

        if (isMounted) {
          setStaircases(loadedStaircases);
        }
      } catch (error) {
        console.error("Error loading staircases:", error);

        if (isMounted) {
          setStaircasesLoadError(true);
        }
      } finally {
        if (isMounted) {
          setIsStaircasesLoading(false);
        }
      }
    };

    loadStaircases();

    return () => {
      isMounted = false;
    };
  }, [
    isAuthReady,
    token,
    validBuildingId,
    buildingId,
    floors,
    hasExistingStaircases,
  ]);

  // ========================================
  // Scroll After Generation
  // ========================================

  useEffect(() => {
    if (!hasGenerated) return;

    staircasesListRef.current?.scrollIntoView({
      behavior: "smooth",
      block: "start",
    });

    const timeoutId = window.setTimeout(() => {
      setHasGenerated(false);
    }, 2500);

    return () => window.clearTimeout(timeoutId);
  }, [hasGenerated]);

  // ========================================
  // Calculate Staircase Count
  // ========================================

  const totalStaircases =
    (Number(mainStaircaseCount) || 0) +
    (Number(emergencyStaircaseCount) || 0) +
    (Number(serviceStaircaseCount) || 0);

  // ========================================
  // Generate Staircases
  // ========================================

  const handleGenerate = () => {
    const counts = [
      {
        count: Number(mainStaircaseCount),
        type: 1301,
        prefix: "M",
        name: "راه‌پله اصلی",
      },
      {
        count: Number(emergencyStaircaseCount),
        type: 1302,
        prefix: "E",
        name: "راه‌پله اضطراری",
      },
      {
        count: Number(serviceStaircaseCount),
        type: 1303,
        prefix: "S",
        name: "راه‌پله خدماتی",
      },
    ];

    // 1. بررسی صحیح و غیرمنفی بودن تعدادها
    const hasInvalidCount = counts.some(
      ({ count }) => !Number.isSafeInteger(count) || count < 0,
    );

    if (hasInvalidCount) {
      toast.error(t("messages.invalidStaircaseCount"));
      return;
    }

    // 2. بررسی مجموع تعدادها
    const totalCount = counts.reduce((sum, item) => sum + item.count, 0);

    if (!Number.isSafeInteger(totalCount)) {
      toast.error(t("messages.staircaseCountTooLarge"));
      return;
    }

    if (totalCount === 0) {
      toast.error(t("messages.noStaircases"));
      return;
    }

    // 3. بررسی وجود طبقات ساختمان
    if (floors.length === 0) {
      toast.error(t("messages.noFloorsAvailable"));
      return;
    }

    // 4. تولید راه‌پله‌ها
    const generatedStaircases: StaircaseDraft[] = [];

    let displayOrder = 1;

    const firstFloorId = floors[0].buildingFloorId;
    const lastFloorId = floors[floors.length - 1].buildingFloorId;

    counts.forEach(({ count, type, prefix, name }) => {
      for (let i = 1; i <= count; i++) {
        generatedStaircases.push({
          StaircaseCode: count === 1 ? prefix : `${prefix}-${i}`,
          StaircaseName: count === 1 ? name : `${name} ${i}`,
          StaircaseType: type,
          Description: "",
          DisplayOrder: displayOrder++,
          StartBuildingFloorId: firstFloorId,
          EndBuildingFloorId: lastFloorId,
        });
      }
    });

    setStaircases(generatedStaircases);
    setHasGenerated(true);
  };

  // ========================================
  // save
  // ========================================

  // const readApiResponse = async (response: Response) => {
  //   const text = await response.text();

  //   let result: any = {};

  //   try {
  //     result = text ? JSON.parse(text) : {};
  //   } catch {
  //     throw new Error(t("messages.invalidServerResponse"));
  //   }

  //   if (!response.ok || result.success === false) {
  //     throw new Error(result.message || t("messages.serverConnectionError"));
  //   }

  //   return result;
  // };

  const readApiResponse = async (response: Response) => {
    const responseText = await response.text();

    console.log("API Response Status:", response.status);
    console.log("API Response URL:", response.url);
    console.log("API Response Body:", responseText);

    let result: any = {};

    try {
      result = responseText ? JSON.parse(responseText) : {};
    } catch {
      throw new Error(
        `Server returned non-JSON response (${response.status}): ${responseText}`,
      );
    }

    if (!response.ok || result.success === false) {
      throw new Error(result.message || `Server error: ${response.status}`);
    }

    return result;
  };

  const handleConfirmSave = async () => {
    if (!buildingId || !token || isSaving) return;

    if (staircase.length === 0) {
      toast.error(t("messages.noStaircases"));
      return;
    }

    // بررسی بازه طبقات تمام راه‌پله‌ها، قبل از هر درخواست ذخیره
    const selectedFloorsByStaircaseCode = new Map<
      string,
      StaircaseFloorOption[]
    >();

    for (const item of staircase) {
      const startIndex = floors.findIndex(
        (floor) => floor.buildingFloorId === item.StartBuildingFloorId,
      );

      const endIndex = floors.findIndex(
        (floor) => floor.buildingFloorId === item.EndBuildingFloorId,
      );

      if (
        !item.StartBuildingFloorId ||
        !item.EndBuildingFloorId ||
        startIndex === -1 ||
        endIndex === -1 ||
        endIndex < startIndex
      ) {
        toast.error(
          t("messages.invalidFloorRange", {
            code: item.StaircaseCode,
          }),
        );
        return;
      }

      selectedFloorsByStaircaseCode.set(
        item.StaircaseCode,
        floors.slice(startIndex, endIndex + 1),
      );
    }

    setIsSaving(true);

    try {
      // 1. بررسی مجدد وضعیت ساختمان
      const latestStatus = await getBuildingStructureStatus(
        Number(buildingId),
        token,
      );

      const hasDependencies =
        latestStatus.unitsCount > 0 || latestStatus.elevatorsCount > 0;

      // 2. دریافت تنظیمات فعلی ساختمان
      const configResponse = await fetch(
        apiUrl(
          `/api/BuildingConfigurations?BuildingId=${buildingId}&IsActive=true`,
        ),
        {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        },
      );

      const configResult = await readApiResponse(configResponse);

      const existingConfiguration = configResult.data?.[0];

      if (!existingConfiguration) {
        throw new Error(t("messages.configurationNotFound"));
      }

      // 3. به‌روزرسانی تعداد راه‌پله‌ها
      const configurationData = {
        basementFloorCount: existingConfiguration.basementFloorCount,
        groundFloorCount: existingConfiguration.groundFloorCount,
        aboveGroundFloorCount: existingConfiguration.aboveGroundFloorCount,
        staircaseCount: staircase.length,
        elevatorCount: existingConfiguration.elevatorCount,
        defaultUnitsPerFloor: existingConfiguration.defaultUnitsPerFloor,
        floorNamingType: existingConfiguration.floorNamingType,
        floorNumberStart: existingConfiguration.floorNumberStart,
        unitNamingType: existingConfiguration.unitNamingType,
        unitNumberPattern: existingConfiguration.unitNumberPattern,
        unitLetterStart: existingConfiguration.unitLetterStart?.trim() || "s",
        unitLetterEnd: existingConfiguration.unitLetterEnd?.trim() || "s",
        isUnitNumberUnique: existingConfiguration.isUnitNumberUnique,
        resetUnitNumberPerFloor: existingConfiguration.resetUnitNumberPerFloor,
        allowExceedFloorCapacity:
          existingConfiguration.allowExceedFloorCapacity,
      };

      const updateConfigResponse = await fetch(
        apiUrl(
          `/api/BuildingConfigurations/${existingConfiguration.buildingConfigurationId}`,
        ),
        {
          method: "PUT",
          headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${token}`,
          },
          credentials: "include",
          body: JSON.stringify(configurationData),
        },
      );

      await readApiResponse(updateConfigResponse);

      // اگر ساختمان وابستگی ندارد و راه‌پله قبلی دارد، ابتدا همه را حذف کن.
      if (latestStatus.staircasesCount > 0 && !hasDependencies) {
        const deleteStaircasesResponse = await fetch(
          apiUrl(`/api/BuildingStaircases/${buildingId}`),
          {
            method: "DELETE",
            headers: {
              Authorization: `Bearer ${token}`,
            },
            credentials: "include",
          },
        );

        await readApiResponse(deleteStaircasesResponse);
      }

      // 4. ثبت گروهی راه‌پله‌ها
      const staircaseItems = staircase.map((item) => ({
        buildingStaircaseId: hasDependencies
          ? (item.BuildingStaircaseId ?? 0)
          : 0,
        buildingId: Number(buildingId),
        staircaseCode: item.StaircaseCode,
        staircaseName: item.StaircaseName,
        staircaseNameEn: "",
        staircaseType: item.StaircaseType,
        isEmergency: item.StaircaseType === 1302,
        description: item.Description ?? "",
        displayOrder: item.DisplayOrder,
        isActive: true,
      }));

      const saveStaircasesResponse = await fetch(
        apiUrl(`/api/BuildingStaircases/bulk`),
        {
          method: "POST",
          headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${token}`,
          },
          credentials: "include",
          body: JSON.stringify({ items: staircaseItems }),
        },
      );

      await readApiResponse(saveStaircasesResponse);

      // 5. دریافت مجدد راه‌پله‌ها برای گرفتن شناسه‌های جدید
      const getStaircasesResponse = await fetch(
        apiUrl(
          `/api/BuildingStaircases?BuildingId=${buildingId}&IsActive=true`,
        ),
        {
          headers: {
            Authorization: `Bearer ${token}`,
          },
          credentials: "include",
        },
      );

      const staircasesResult = await readApiResponse(getStaircasesResponse);

      // 6. ساخت ارتباط راه‌پله‌ها با طبقات
      const floorStaircaseItems: {
        buildingFloorStaircaseId: number;
        buildingId: number;
        buildingFloorId: number;
        buildingStaircaseId: number;
        isActive: boolean;
      }[] = [];

      staircase.forEach((item) => {
        const savedStaircase = staircasesResult.data.find(
          (saved: any) => saved.StaircaseCode === item.StaircaseCode,
        );

        if (!savedStaircase) {
          throw new Error(
            t("messages.staircaseIdNotFound", {
              code: item.StaircaseCode,
            }),
          );
        }

        const selectedFloors =
          selectedFloorsByStaircaseCode.get(item.StaircaseCode) ?? [];

        selectedFloors.forEach((floor) => {
          floorStaircaseItems.push({
            buildingFloorStaircaseId: 0,
            buildingId: Number(buildingId),
            buildingFloorId: floor.buildingFloorId,
            buildingStaircaseId: savedStaircase.BuildingStaircaseId,
            isActive: true,
          });
        });
      });

      // 7. ثبت گروهی ارتباط‌ها
      const saveRelationshipsResponse = await fetch(
        apiUrl(`/api/BuildingFloorStaircases/bulk`),
        {
          method: "POST",
          headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${token}`,
          },
          credentials: "include",
          body: JSON.stringify({
            items: floorStaircaseItems,
          }),
        },
      );

      await readApiResponse(saveRelationshipsResponse);

      toast.success(t("messages.saveSuccess"));
      setSaveDialogOpen(false);
    } catch (error) {
      console.error("Save staircases error:", error);

      toast.error(
        error instanceof Error ? error.message : t("messages.saveError"),
      );
    } finally {
      setIsSaving(false);
    }
  };
  if (
    !isAuthReady ||
    isStatusLoading ||
    (hasExistingFloors && isFloorsLoading) ||
    (hasExistingStaircases && isStaircasesLoading)
  ) {
    return <StaircaseSkeleton />;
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
          icon={<DoorStairwell className="size-5" />}
          backHref={`/${locale}/building/structure?buildingId=${buildingId}`}
          backLabel={t("backTobuildingStructure")}
          className="mb-4"
        />

        {isStatusLoading && (
          <div className="rounded-xl border bg-muted/30 p-5 text-center">
            <p className="text-sm text-muted-foreground">
              {t("messages.loadingStatus")}
            </p>
          </div>
        )}

        {!isStatusLoading && statusError && (
          <div className="rounded-xl border border-destructive/25 bg-destructive/5 p-5 text-center">
            <p className="text-sm text-destructive">
              {t("messages.statusLoadError")}
            </p>
          </div>
        )}

        {/* خطای دریافت طبقات */}
        {!isStatusLoading && !statusError && floorsLoadError && (
          <div className="rounded-xl border border-destructive/25 bg-destructive/5 p-5 text-center">
            <p className="text-sm text-destructive">
              {t("messages.floorsLoadError")}
            </p>
          </div>
        )}

        {/* خطای دریافت راه‌پله‌ها */}
        {!isStatusLoading &&
          !statusError &&
          !floorsLoadError &&
          staircasesLoadError && (
            <div className="rounded-xl border border-destructive/25 bg-destructive/5 p-5 text-center">
              <p className="text-sm text-destructive">
                {t("messages.staircasesLoadError")}
              </p>
            </div>
          )}

        {!isStatusLoading &&
          !statusError &&
          !floorsLoadError &&
          !staircasesLoadError &&
          !hasDependentData && (
            <InsetPanel className="space-y-7 p-4 md:p-6">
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
                  {/* تعداد راه‌پله اصلی */}
                  <RaisedPanel className="p-4">
                    <Field className="gap-2">
                      <FieldLabel htmlFor="mainStaircaseCount">
                        {t("mainStaircaseCount")}
                      </FieldLabel>

                      <Input
                        id="mainStaircaseCount"
                        name="mainStaircaseCount"
                        type="number"
                        min={0}
                        step={1}
                        placeholder="0"
                        value={mainStaircaseCount}
                        onChange={(e) => setMainStaircaseCount(e.target.value)}
                        className="h-11 text-base font-semibold"
                      />
                    </Field>
                  </RaisedPanel>

                  {/* تعداد راه‌پله اضطراری */}
                  <RaisedPanel className="p-4">
                    <Field className="gap-2">
                      <FieldLabel htmlFor="emergencyStaircaseCount">
                        {t("emergencyStaircaseCount")}
                      </FieldLabel>

                      <Input
                        id="emergencyStaircaseCount"
                        name="emergencyStaircaseCount"
                        type="number"
                        min={0}
                        step={1}
                        placeholder="0"
                        value={emergencyStaircaseCount}
                        onChange={(e) =>
                          setEmergencyStaircaseCount(e.target.value)
                        }
                        className="h-11 text-base font-semibold"
                      />
                    </Field>
                  </RaisedPanel>

                  {/* تعداد راه‌پله خدماتی */}
                  <RaisedPanel className="p-4">
                    <Field className="gap-2">
                      <FieldLabel htmlFor="serviceStaircaseCount">
                        {t("serviceStaircaseCount")}
                      </FieldLabel>

                      <Input
                        id="serviceStaircaseCount"
                        name="serviceStaircaseCount"
                        type="number"
                        min={0}
                        step={1}
                        placeholder="0"
                        value={serviceStaircaseCount}
                        onChange={(e) =>
                          setServiceStaircaseCount(e.target.value)
                        }
                        className="h-11 text-base font-semibold"
                      />
                    </Field>
                  </RaisedPanel>
                </FieldGroup>

                {/* مجموع راه‌پله‌ها */}
                <div className="flex items-center justify-between gap-4 rounded-xl border border-primary/15 bg-primary/5 px-4 py-4">
                  <div>
                    <p className="text-sm font-semibold">{t("total")}</p>

                    <p className="mt-1 text-xs text-muted-foreground">
                      {t("totalDescription")}
                    </p>
                  </div>

                  <div className="flex min-w-16 items-center justify-center rounded-lg bg-background px-4 py-2 text-xl font-bold tabular-nums text-primary shadow-sm">
                    {totalStaircases}
                  </div>
                </div>

                <Button onClick={handleGenerate} className="primary-action">
                  {t("actions.generate")}
                </Button>
              </section>
            </InsetPanel>
          )}

        {/* ========================================
            Staircase Lists
        ======================================== */}

        {!isStatusLoading &&
          !statusError &&
          !floorsLoadError &&
          !staircasesLoadError && (
            <div
              ref={staircasesListRef}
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
                <StaircaseList
                  type={1301}
                  staircases={staircase}
                  setStaircases={setStaircases}
                  floors={floors}
                />

                <StaircaseList
                  type={1302}
                  staircases={staircase}
                  setStaircases={setStaircases}
                  floors={floors}
                />

                <StaircaseList
                  type={1303}
                  staircases={staircase}
                  setStaircases={setStaircases}
                  floors={floors}
                />
              </div>
            </div>
          )}
        {/* هشدار و ثبت */}
        {staircase.length > 0 &&
          !isStatusLoading &&
          !statusError &&
          !floorsLoadError &&
          !staircasesLoadError && (
            <>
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
                      disabled={isSaving}
                      onClick={handleConfirmSave}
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
