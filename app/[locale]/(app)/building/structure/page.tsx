"use client";
import { useState, useEffect, useContext } from "react";
import { apiUrl } from "@/lib/api/config";
import { AuthContext } from "@/context/AuthProvider";
import {
  getBuildingStructureStatus,
  type BuildingStructureStatus,
} from "@/lib/building/buildingStructureStatus";
import type { BuildingDraft } from "@/components/custom/building/SingleBuildingFields";
import { useRouter } from "next/navigation";
import PageCard from "@/components/custom/PageCard";
import PageHeader from "@/components/custom/PageHeader";
import { useTranslations, useLocale } from "next-intl";
import {
  Building2,
  Layers,
  Pencil,
  DoorStairwell,
  DoorClosed,
} from "lucide-react";
import VerticalStepper from "@/components/custom/VerticalStepper";
import { Button } from "@/components/ui/button";
import InsetPanel from "@/components/custom/InsetPanel";
import BuildingSelector from "@/components/custom/building/BuildingSelector";
type locale = "fa" | "en";
export default function Structure() {
  const router = useRouter();
  const locale = useLocale() as locale;
  const t = useTranslations("buildingStructure");
  const t_setupGuide = useTranslations(
    "buildingStructure.physicalStructureGuide",
  );
  const t_building = useTranslations("building");
  const { token, isAuthReady, user } = useContext(AuthContext);
  const [orgType, setOrgType] = useState<number | null>(null);
  const [buildings, setBuildings] = useState<BuildingDraft[]>([]);
  const [selectedBuildingId, setSelectedBuildingId] = useState<number | null>(
    null,
  );
  const [isLoading, setIsLoading] = useState(true);

  const selectedBuilding = buildings.find(
    (building) => building.buildingId === selectedBuildingId,
  );

  const [structureStatus, setStructureStatus] =
    useState<BuildingStructureStatus | null>(null);

  const [isStatusLoading, setIsStatusLoading] = useState(false);

  useEffect(() => {
    if (!isAuthReady || !token || !user?.orgId) return;

    const getOrgData = async () => {
      try {
        setIsLoading(true);

        // دریافت اطلاعات سازمان
        const orgResponse = await fetch(
          apiUrl(`/api/Organizations?orgId=${user.orgId}`),
          {
            method: "GET",
            credentials: "include",
            headers: {
              Authorization: `Bearer ${token}`,
            },
          },
        );

        if (!orgResponse.ok) {
          throw new Error("Failed to load organization");
        }

        const orgResult = await orgResponse.json();
        const orgData = orgResult.data?.[0];

        if (!orgData) {
          throw new Error("ORGANIZATION_NOT_FOUND");
        }

        setOrgType(orgData.orgType);

        // دریافت ساختمان‌های سازمان
        const buildingResponse = await fetch(
          apiUrl(`/api/Buildings/by-org/${user.orgId}`),
          {
            method: "GET",
            credentials: "include",
            headers: {
              Authorization: `Bearer ${token}`,
            },
          },
        );

        if (!buildingResponse.ok) {
          throw new Error("Failed to load buildings");
        }

        const buildingResult = await buildingResponse.json();

        const buildingList: BuildingDraft[] = buildingResult.data.map(
          (item: BuildingDraft) => ({
            buildingId: item.buildingId,
            buildingName: item.buildingName,
            buildingAddress: item.buildingAddress,
            buildingDescription: item.buildingDescription,
          }),
        );

        setBuildings(buildingList);

        // ساختمان مستقل: انتخاب خودکار
        if (orgData.orgType === 1001 && buildingList.length > 0) {
          setSelectedBuildingId(buildingList[0].buildingId);
        }
      } catch (error) {
        console.error("Failed to load structure data:", error);
      } finally {
        setIsLoading(false);
      }
    };

    getOrgData();
  }, [isAuthReady, token, user?.orgId]);

  useEffect(() => {
    if (!isAuthReady || !token || !selectedBuildingId) {
      setStructureStatus(null);
      return;
    }

    const loadStructureStatus = async () => {
      try {
        setIsStatusLoading(true);

        const status = await getBuildingStructureStatus(
          selectedBuildingId,
          token,
        );

        setStructureStatus(status);
      } catch (error) {
        console.error("Failed to load building structure status:", error);
        setStructureStatus(null);
      } finally {
        setIsStatusLoading(false);
      }
    };

    loadStructureStatus();
  }, [isAuthReady, token, selectedBuildingId]);

  const renderCountStatus = (
    count: number | null | undefined,
    label: string,
  ) => {
    if (isStatusLoading) {
      return (
        <span className="text-xs text-muted-foreground">
          {t_setupGuide("status.loading")}
        </span>
      );
    }

    if (count === null || count === undefined) {
      return (
        <span className="text-xs text-destructive">
          {t_setupGuide("status.unavailable")}
        </span>
      );
    }

    return (
      <span className="rounded-full bg-primary/10 px-2.5 py-1 text-xs font-medium text-primary">
        {count} {label}
      </span>
    );
  };

  return (
    <div className="mx-2 mb-2 flex min-h-0 flex-1 flex-col md:ms-0">
      <PageCard contentClassName="gap-y-4 p-8 md:p-12">
        <PageHeader
          title={t("title")}
          description={t("description")}
          icon={<Building2 className="size-5" />}
          backHref="/building"
          backLabel={t_building("backToBuildings")}
          className="mb-4"
        />

        {isLoading ? (
          <div className="space-y-3">
            <div className="h-20 animate-pulse rounded-xl bg-muted/50" />
            <div className="h-32 animate-pulse rounded-xl bg-muted/50" />
          </div>
        ) : (
          <>
            {/* انتخاب ساختمان در مجتمع‌ها */}
            {orgType === 1002 && (
              <BuildingSelector
                buildings={buildings}
                selectedBuildingId={selectedBuildingId}
                onChange={setSelectedBuildingId}
              />
            )}

            {/* نمایش مشخصات ساختمان انتخاب‌شده */}
            {/* {selectedBuilding && (
              <InsetPanel className="flex items-center gap-3 p-4">
                <div className="flex size-11 shrink-0 items-center justify-center rounded-xl bg-primary/10 text-primary">
                  <Building2 className="size-5" />
                </div>

                <div className="min-w-0">
            
                  <p className="mt-1 truncate text-sm font-semibold">
                    {selectedBuilding.buildingName}
                  </p>

                  {selectedBuilding.buildingAddress && (
                    <p className="mt-1 text-xs text-muted-foreground">
                      {selectedBuilding.buildingAddress}
                    </p>
                  )}
                </div>
              </InsetPanel>
            )} */}

            {/* مراحل تنظیم ساختار فقط پس از انتخاب ساختمان */}
            {selectedBuildingId !== null && (
              <InsetPanel className="p-4">
                {selectedBuilding && (
                  <div className="mb-5 flex items-center gap-3 rounded-xl border border-emerald-500/30 bg-emerald-500/10 p-4">
                    <div className="flex size-11 shrink-0 items-center justify-center rounded-xl bg-emerald-500/15 text-emerald-700 dark:text-emerald-400">
                      <Building2 className="size-5" />
                    </div>

                    <div className="min-w-0">
                      <p className="text-sm font-semibold text-emerald-800 dark:text-emerald-300">
                        {t_setupGuide("activeBuilding.title")}
                      </p>

                      <p className="mt-1 truncate text-base font-bold">
                        {selectedBuilding.buildingName}
                      </p>

                      <p className="mt-1 text-xs text-muted-foreground">
                        {t_setupGuide("activeBuilding.description")}
                      </p>
                    </div>
                  </div>
                )}

                <VerticalStepper
                  steps={[
                    {
                      title: t_setupGuide("steps.floors.title"),
                      description: t_setupGuide("steps.floors.description"),
                      icon: <Layers className="size-5 text-primary" />,
                      status: renderCountStatus(
                        structureStatus?.floorsCount,
                        t_setupGuide("status.labels.floors"),
                      ),
                      action: (
                        <Button
                          size="sm"
                          variant="outline"
                          onClick={() =>
                            router.push(
                              `/${locale}/building/structure/floor?buildingId=${selectedBuildingId}&buildingName=${encodeURIComponent(selectedBuilding?.buildingName ?? "")}`,
                            )
                          }
                        >
                          <Pencil className="size-3.5" />
                          {t_setupGuide("actions.manage")}
                        </Button>
                      ),
                    },
                    {
                      title: t_setupGuide("steps.staircases.title"),
                      description: t_setupGuide("steps.staircases.description"),
                      icon: <DoorStairwell className="size-5 text-primary" />,
                      status: renderCountStatus(
                        structureStatus?.staircasesCount,
                        t_setupGuide("status.labels.staircases"),
                      ),
                      action: (
                        <Button
                          size="sm"
                          variant="outline"
                          onClick={() =>
                            router.push(
                              `/${locale}/building/structure/staircase?buildingId=${selectedBuildingId}&buildingName=${encodeURIComponent(selectedBuilding?.buildingName ?? "")}`,
                            )
                          }
                        >
                          <Pencil className="size-3.5" />
                          {t_setupGuide("actions.manage")}
                        </Button>
                      ),
                    },
                    {
                      title: t_setupGuide("steps.elevators.title"),
                      description: t_setupGuide("steps.elevators.description"),
                      icon: (
                        <img
                          src="/images/icons/elevator.svg"
                          alt=""
                          className="h-5 w-5 object-contain"
                        />
                      ),
                      status: renderCountStatus(
                        structureStatus?.elevatorsCount,
                        t_setupGuide("status.labels.elevators"),
                      ),
                      action: (
                        <Button
                          size="sm"
                          variant="outline"
                          onClick={() =>
                            router.push(
                              `/${locale}/building/edit?buildingId=${selectedBuildingId}`,
                            )
                          }
                        >
                          <Pencil className="size-3.5" />
                          {t_setupGuide("actions.manage")}
                        </Button>
                      ),
                    },
                    {
                      title: t_setupGuide("steps.units.title"),
                      description: t_setupGuide("steps.units.description"),
                      icon: <DoorClosed className="size-5 text-primary" />,
                      status: renderCountStatus(
                        structureStatus?.unitsCount,
                        t_setupGuide("status.labels.units"),
                      ),
                      action: (
                        <Button
                          size="sm"
                          variant="outline"
                          onClick={() =>
                            router.push(
                              `/${locale}/building/edit?buildingId=${selectedBuildingId}`,
                            )
                          }
                        >
                          <Pencil className="size-3.5" />
                          {t_setupGuide("actions.manage")}
                        </Button>
                      ),
                    },
                  ]}
                />
              </InsetPanel>
            )}
          </>
        )}
      </PageCard>
    </div>
  );

  // return (
  //   <div className="mx-2 md:ms-0 mb-2 flex min-h-0 flex-1 flex-col">
  //     <PageCard contentClassName="gap-y-4 p-8 md:p-12">
  //       <PageHeader
  //         title={t("title")}
  //         description={t("description")}
  //         icon={<Building2 className="size-5" />}
  //         backHref="/building"
  //         backLabel={t_building("backToBuildings")}
  //         className="mb-4 "
  //       />

  //       <InsetPanel className="p-4">
  //         <VerticalStepper
  //           steps={[
  //             {
  //               title: t_setupGuide("steps.floors.title"),
  //               description: t_setupGuide("steps.floors.description"),
  //               icon: <Layers className="size-5 text-primary" />,
  //               action: (
  //                 <Button
  //                   size="sm"
  //                   variant="outline"
  //                   onClick={() =>
  //                     router.push(`/${locale}/building/structure/floor`)
  //                   }
  //                 >
  //                   <Pencil className="size-3.5" />
  //                   {t_setupGuide("actions.manage")}
  //                 </Button>
  //               ),
  //             },
  //             {
  //               title: t_setupGuide("steps.staircases.title"),
  //               description: t_setupGuide("steps.staircases.description"),
  //               icon: <DoorStairwell className="size-5 text-primary" />,
  //               action: (
  //                 <Button
  //                   size="sm"
  //                   variant="outline"
  //                   onClick={() => router.push(`/${locale}/building/edit`)}
  //                 >
  //                   <Pencil className="size-3.5" />
  //                   {t_setupGuide("actions.manage")}
  //                 </Button>
  //               ),
  //             },
  //             {
  //               title: t_setupGuide("steps.elevators.title"),
  //               description: t_setupGuide("steps.elevators.description"),
  //               icon: (
  //                 <img
  //                   src="/images/icons/elevator.svg"
  //                   alt=""
  //                   className="h-5 w-5 object-contain"
  //                 />
  //               ),
  //               action: (
  //                 <Button
  //                   size="sm"
  //                   variant="outline"
  //                   onClick={() => router.push(`/${locale}/building/edit`)}
  //                 >
  //                   <Pencil className="size-3.5" />
  //                   {t_setupGuide("actions.manage")}
  //                 </Button>
  //               ),
  //             },

  //             {
  //               title: t_setupGuide("steps.units.title"),
  //               description: t_setupGuide("steps.units.description"),
  //               icon: <DoorClosed className="size-5 text-primary" />,
  //               action: (
  //                 <Button
  //                   size="sm"
  //                   variant="outline"
  //                   onClick={() => router.push(`/${locale}/building/edit`)}
  //                 >
  //                   <Pencil className="size-3.5" />
  //                   {t_setupGuide("actions.manage")}
  //                 </Button>
  //               ),
  //             },
  //           ]}
  //         />
  //       </InsetPanel>
  //     </PageCard>
  //   </div>
  // );
}
