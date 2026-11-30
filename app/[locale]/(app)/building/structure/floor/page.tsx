"use client";

import { useState, useContext } from "react";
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

type locale = "fa" | "en";
export default function Floor() {
  const { token } = useContext(AuthContext);
  const [floors, setFloors] = useState<FloorDraft[]>([]);
  const locale = useLocale() as locale;
  const searchParams = useSearchParams();
  const buildingId = searchParams.get("buildingId");
  const buildingName = searchParams.get("buildingName");
  const validBuildingId =
    buildingId !== null &&
    Number.isInteger(Number(buildingId)) &&
    Number(buildingId) > 0;
  //dic
  const t = useTranslations("buildingStructure.floor");
  // تعداد طبقات
  const [basementFloorCount, setBasementFloorCount] = useState("0");
  const [groundFloorCount, setGroundFloorCount] = useState("0");
  const [aboveGroundFloorCount, setAboveGroundFloorCount] = useState("0");
  const [saveDialogOpen, setSaveDialogOpen] = useState(false);
  const [isSaving, setIsSaving] = useState(false);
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
          floorCode: "g",
          floorName: "همکف ",
          floorNameEn: "ground ",
          floorType: 1802,
        });
      } else {
        for (let i = 0; i < Number(groundFloorCount); i++) {
          groundFloors.push({
            floorNumber: i,
            floorCode: "g-" + i.toString(),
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
          floorCode: "f",
          floorName: "طبقه ",
          floorNameEn: "floor ",
          floorType: 1803,
        });
      } else {
        // let i = groundFloors.length;
        for (let i = 1; i <= Number(aboveGroundFloorCount); i++) {
          aboveGroundFloors.push({
            floorNumber: i,
            floorCode: "f-" + i.toString(),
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
  };

  // const handleConfirmSave = async () => {
  //   if (!validBuildingId) {
  //     console.error("Invalid buildingId:", buildingId);
  //     return;
  //   }

  //   try {
  //     setIsSaving(true);

  //     // مرحله اول: دریافت تنظیمات ساختمان
  //     const getResponse = await fetch(
  //       apiUrl(
  //         `/api/BuildingConfigurations?BuildingId=${buildingId}&PageNumber=1&PageSize=500`,
  //       ),
  //       {
  //         method: "GET",
  //         credentials: "include",
  //         headers: {
  //           Authorization: `Bearer ${token}`,
  //         },
  //       },
  //     );

  //     const getText = await getResponse.text();

  //     let getResult;

  //     try {
  //       getResult = JSON.parse(getText);
  //     } catch {
  //       console.error("Configuration GET returned non-JSON:", getText);
  //       return;
  //     }

  //     console.log("Configuration GET status:", getResponse.status);
  //     console.log("Configuration GET response:", getResult);

  //     if (!getResponse.ok || getResult.success === false) {
  //       console.error("Configuration GET failed:", getResult);
  //       return;
  //     }

  //     // مرحله دوم: آماده‌سازی اطلاعات طبقات
  //     const items = floors.map((floor) => ({
  //       ...floor,
  //       buildingId: Number(buildingId),
  //       buildingFloorId: 0,
  //       maxUnits: 0,
  //       isActive: true,
  //     }));

  //     console.log("Floor payload:", JSON.stringify({ items }, null, 2));

  //     // مرحله سوم: ثبت طبقات
  //     const floorResponse = await fetch(
  //       apiUrl("/api/BuildingFloors/bulk-save"),
  //       {
  //         method: "POST",
  //         credentials: "include",
  //         headers: {
  //           "Content-Type": "application/json",
  //           Authorization: `Bearer ${token}`,
  //         },
  //         body: JSON.stringify({ items }),
  //       },
  //     );

  //     const floorText = await floorResponse.text();

  //     let floorResult;

  //     try {
  //       floorResult = JSON.parse(floorText);
  //     } catch {
  //       console.error("Floor API returned non-JSON:", floorText);
  //       return;
  //     }

  //     console.log("Floor POST status:", floorResponse.status);
  //     console.log("Floor POST response:", floorResult);

  //     if (!floorResponse.ok || floorResult.success === false) {
  //       console.error("Floor save failed:", floorResult);
  //       return;
  //     }

  //     // ثبت موفق
  //     console.log("Floors saved successfully.");

  //     setSaveDialogOpen(false);
  //   } catch (error) {
  //     console.error("Configuration save error:", error);
  //   } finally {
  //     setIsSaving(false);
  //   }
  // };

  const handleConfirmSave = async () => {
    if (!validBuildingId) {
      console.error("Invalid buildingId:", buildingId);
      return;
    }

    try {
      setIsSaving(true);

      // اطلاعات جدول BuildingConfigurations
      const configurationData = {
        buildingId: Number(buildingId),

        // اطلاعاتی که در همین صفحه داریم
        basementFloorCount: Number(basementFloorCount),
        groundFloorCount: Number(groundFloorCount),
        aboveGroundFloorCount: Number(aboveGroundFloorCount),

        // مقادیر اولیه برای صفحات بعدی
        staircaseCount: 0,
        elevatorCount: 0,
        defaultUnitsPerFloor: 1,

        floorNamingType: 1501,
        floorNumberStart: 0,

        unitNamingType: 1401,
        unitNumberPattern: 1702,
        unitLetterStart: "s",
        unitLetterEnd: "s",

        isUnitNumberUnique: true,
        resetUnitNumberPerFloor: true,
        allowExceedFloorCapacity: true,

        isActive: true,
      };

      console.log("Configuration payload:", configurationData);

      // مرحله اول: ثبت Configuration
      const configResponse = await fetch(
        apiUrl("/api/BuildingConfigurations"),
        {
          method: "POST",
          credentials: "include",
          headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${token}`,
          },
          body: JSON.stringify(configurationData),
        },
      );

      const configResult = await configResponse.json();

      console.log("Configuration POST response:", configResult);

      if (!configResponse.ok) {
        console.error("Configuration save failed:", configResult);
        return;
      }

      // مرحله دوم: دریافت فهرست Configurationها برای بررسی
      const getResponse = await fetch(apiUrl("/api/BuildingConfigurations"), {
        method: "GET",
        credentials: "include",
      });

      const getResult = await getResponse.json();

      console.log("Configuration GET response:", getResult);
    } catch (error) {
      console.error("Configuration save error:", error);
    } finally {
      setIsSaving(false);
    }
  };

  // const handleConfirmSave = async () => {
  //   if (!validBuildingId) {
  //     console.error("Invalid buildingId:", buildingId);
  //     return;
  //   }

  //   try {
  //     setIsSaving(true);

  //     const items = floors.map((floor) => ({
  //       ...floor,
  //       buildingId: Number(buildingId),
  //       buildingFloorId: 0,
  //       maxUnits: 0,
  //       isActive: true,
  //     }));

  //     console.log("buildingId:", buildingId);
  //     console.log("Floor payload:", JSON.stringify({ items }, null, 2));

  //     const response = await fetch(apiUrl("/api/BuildingFloors/bulk-save"), {
  //       method: "POST",
  //       headers: {
  //         "Content-Type": "application/json",
  //       },
  //       body: JSON.stringify({ items }),
  //     });

  //     if (!response.ok) {
  //       const errorBody = await response.text();
  //       console.error("Save Floor API error:", response.status, errorBody);
  //       return;
  //     }

  //     setSaveDialogOpen(false);
  //   } catch (error) {
  //     console.error("Failed to save floors:", error);
  //   } finally {
  //     setIsSaving(false);
  //   }
  // };

  return (
    <div className="mx-2 mb-2 flex min-h-0 flex-1 flex-col md:ms-0">
      <PageCard contentClassName="gap-y-4 p-5 md:p-8 lg:p-10">
        <PageHeader
          title={t("title")}
          description={
            buildingName
              ? `${t("description")} · ${
                  locale === "fa" ? "ساختمان:" : "Building:"
                } ${buildingName}`
              : t("description")
          }
          icon={<Layers className="size-5" />}
          backHref={`/${locale}/building/structure?buildingId=${buildingId}`}
          backLabel={t("backTobuildingStructure")}
          className="mb-4"
        />

        <InsetPanel className="space-y-7 p-4 md:p-6">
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
              <h3 className="text-base font-semibold">{t("CountSubTitle")}</h3>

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
                    onChange={(e) => setAboveGroundFloorCount(e.target.value)}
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

          {/* لیست طبقات */}
          {floors.length > 0 && (
            <div className="flex gap-4  flex-col justify-between sm:flex-row">
              {/* <div className="grid grid-cols-1 gap-4 lg:grid-cols-3"> */}
              <FloorList
                type={1801}
                floors={floors}
                setFloors={setFloors}
              ></FloorList>

              <FloorList
                type={1802}
                floors={floors}
                setFloors={setFloors}
              ></FloorList>

              <FloorList
                type={1803}
                floors={floors}
                setFloors={setFloors}
              ></FloorList>
            </div>
          )}
        </InsetPanel>

        {floors.length > 0 && (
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
                  <AlertDialogTitle>{t("saveConfirm.title")}</AlertDialogTitle>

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
