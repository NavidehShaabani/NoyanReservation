import { apiUrl } from "@/lib/api/config";

export type BuildingStructureStatus = {
  floorsCount: number;
  unitsCount: number;
  elevatorsCount: number;
  staircasesCount: number;
};

// دریافت تعداد رکوردهای یک جدول
async function getTableCount(
  endpoint: string,
  buildingId: number,
  token: string,
): Promise<number> {
  const response = await fetch(apiUrl(`${endpoint}?BuildingId=${buildingId}`), {
    method: "GET",
    credentials: "include",
    headers: {
      Authorization: `Bearer ${token}`,
    },
  });

  if (!response.ok) {
    const errorBody = await response.text();

    console.error("Building structure API error:", {
      endpoint,
      status: response.status,
      statusText: response.statusText,
      url: response.url,
      body: errorBody,
    });

    throw new Error(
      `Failed to get data from ${endpoint} (HTTP ${response.status})`,
    );
  }

  const result = await response.json();

  if (!result.success || !Array.isArray(result.data)) {
    throw new Error(`Invalid response from ${endpoint}`);
  }

  return result.data.length;
}

// دریافت وضعیت اطلاعات چهار جدول ساختمان
export async function getBuildingStructureStatus(
  buildingId: number,
  token: string,
): Promise<BuildingStructureStatus> {
  if (!buildingId || buildingId <= 0) {
    throw new Error("Invalid buildingId");
  }

  if (!token) {
    throw new Error("Authentication token is missing");
  }

  const [floorsCount, unitsCount, elevatorsCount, staircasesCount] =
    await Promise.all([
      getTableCount("/api/BuildingFloors", buildingId, token),
      getTableCount("/api/Units", buildingId, token),
      getTableCount("/api/BuildingElevators", buildingId, token),
      getTableCount("/api/BuildingStaircases", buildingId, token),
    ]);

  return {
    floorsCount,
    unitsCount,
    elevatorsCount,
    staircasesCount,
  };
}
