import PageCard from "@/components/custom/PageCard";
import PageHeader from "@/components/custom/PageHeader";
import { useTranslations, useLocale } from "next-intl";
import { useSearchParams } from "next/navigation";
import { DoorStairwell } from "lucide-react";
type locale = "fa" | "en";
export default function Staircase() {
  const locale = useLocale() as locale;
  const t = useTranslations("staircase");
  //params
  const searchParams = useSearchParams();
  const buildingId = searchParams.get("buildingId");
  const buildingName = searchParams.get("buildingName");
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
          icon={<DoorStairwell className="size-5" />}
          backHref={`/${locale}/building/structure?buildingId=${buildingId}`}
          backLabel={t("backTobuildingStructure")}
          className="mb-4"
        />
      </PageCard>
    </div>
  );
}
