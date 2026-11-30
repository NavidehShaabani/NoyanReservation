// "use client";
// import { useState } from "react";
// import RaisedPanel from "../RaisedPanel";
// import { ArrowUpFromLine, ArrowDownToLine, Minus } from "lucide-react";
// import { Badge } from "@/components/ui/badge";
// import { Input } from "@/components/ui/input";
// import { Button } from "@/components/ui/button";
// import { useTranslations } from "next-intl";
// import {
//   AlertDialog,
//   AlertDialogCancel,
//   AlertDialogContent,
//   AlertDialogDescription,
//   AlertDialogFooter,
//   AlertDialogHeader,
//   AlertDialogTitle,
// } from "@/components/ui/alert-dialog";
// export type FloorDraft = {
//   floorNumber: number;
//   floorCode: string;
//   floorName: string;
//   floorNameEn: string;
//   floorType: number;
// };
// export type FloorListProps = {
//   type: number;
//   floors: FloorDraft[];
//   // setFloors: React.Dispatch<React.SetStateAction<FloorDraft[]>>;
//   setFloors: (value: React.SetStateAction<FloorDraft[]>) => void;
// };
// export default function FloorList({ type, floors, setFloors }: FloorListProps) {
//   const t = useTranslations("buildingStructure.floor");
//   const [floorToDelete, setFloorToDelete] = useState<FloorDraft | null>(null);

//   async function handleConfirmDelete() {
//     if (!floorToDelete) return;
//     //await onDeleteBuilding(buildingToDelete);

//     setFloorToDelete(null);
//   }

//   return (
//     <section className="space-y-5">
//       <RaisedPanel className="p-4">
//         <div className="mb-5 flex items-center gap-3">
//           <div className="flex size-9 shrink-0 items-center justify-center rounded-xl bg-primary/10 text-primary">
//             {type === 1801 && <ArrowDownToLine className="size-5" />}
//             {type === 1802 && <Minus className="size-5" />}
//             {type === 1803 && <ArrowUpFromLine className="size-5" />}
//           </div>

//           <div className="flex-1 space-y-1">
//             <p className="text-sm font-semibold text-foreground">
//               {type === 1801 && t("guide.basement.title")}
//               {type === 1802 && t("guide.ground.title")}
//               {type === 1803 && t("guide.aboveGround.title")}
//             </p>
//           </div>
//           <div>
//             <Badge className="bg-secondary text-primary">
//               {floors.filter((a) => a.floorType === type).length +
//                 " " +
//                 (floors.filter((a) => a.floorType === type).length < 2
//                   ? t("floor")
//                   : t("floors"))}
//             </Badge>
//           </div>
//         </div>

//         {floors.map(
//           (floor, index) =>
//             floor.floorType === type && (
//               <div
//                 key={index}
//                 className="grid  grid-cols-[30px_minmax(0,1fr)] items-center gap-2 my-1  rounded-xl  bg-background p-2 transition-colors  hover:bg-primary/[0.05]"
//               >
//                 <div>{floor.floorCode}</div>
//                 <div>
//                   <Input
//                     id={`f${index}`}
//                     name={`f${index}`}
//                     type="text"
//                     value={floor.floorName}
//                     onChange={(e) => {
//                       setFloors((prev) =>
//                         prev.map((item, i) =>
//                           i === index
//                             ? { ...item, floorName: e.target.value }
//                             : item,
//                         ),
//                       );
//                       console.log(floors);
//                     }}
//                     className="h-9 text-base font-semibold"
//                   />
//                 </div>
//                 {/* <div className="grid justify-items-center">
//                   <Button
//                     type="button"
//                     variant="ghost"
//                     size="icon"
//                     onClick={() => setFloorToDelete(floor)}
//                   >
//                     <Trash className="size-4 text-destructive" />
//                   </Button>
//                 </div> */}
//               </div>
//             ),
//         )}

//         {/* <AlertDialog
//           open={floorToDelete !== null}
//           onOpenChange={(open) => {
//             if (!open) setFloorToDelete(null);
//           }}
//         >
//           <AlertDialogContent>
//             <AlertDialogHeader>
//               <AlertDialogTitle>
//                 {t("floorList.deleteFloorConfirmTitle")}
//               </AlertDialogTitle>

//               <AlertDialogDescription>
//                 {t("floorList.deleteFloorConfirmDesciption1")}«
//                 {floorToDelete?.floorName}»{" "}
//                 {t("floorList.deleteFloorConfirmDesciption2")}
//               </AlertDialogDescription>
//             </AlertDialogHeader>

//             <AlertDialogFooter>
//               <AlertDialogCancel>
//                 {t("floorList.deleteFloorConfirmCancelButton")}
//               </AlertDialogCancel>

//               <Button
//                 type="button"
//                 onClick={handleConfirmDelete}
//                 className="bg-destructive text-white hover:bg-destructive/90"
//               >
//                 {t("floorList.deleteFloorConfirmDeleteButton")}
//               </Button>
//             </AlertDialogFooter>
//           </AlertDialogContent>
//         </AlertDialog> */}
//       </RaisedPanel>
//     </section>
//   );
// }

"use client";

import RaisedPanel from "../RaisedPanel";
import { ArrowUpFromLine, ArrowDownToLine, Minus } from "lucide-react";
import { Badge } from "@/components/ui/badge";
import { Input } from "@/components/ui/input";
import { useTranslations } from "next-intl";
import { Info, PencilLine } from "lucide-react";
export type FloorDraft = {
  floorNumber: number;
  floorCode: string;
  floorName: string;
  floorNameEn: string;
  floorType: number;
};

export type FloorListProps = {
  type: number;
  floors: FloorDraft[];
  setFloors: (value: React.SetStateAction<FloorDraft[]>) => void;
};

export default function FloorList({ type, floors, setFloors }: FloorListProps) {
  const t = useTranslations("buildingStructure.floor");

  const groupFloors = floors.filter((floor) => floor.floorType === type);

  const groupInfo = {
    1801: {
      title: t("guide.basement.title"),
      icon: <ArrowDownToLine className="size-5" />,
    },
    1802: {
      title: t("guide.ground.title"),
      icon: <Minus className="size-5" />,
    },
    1803: {
      title: t("guide.aboveGround.title"),
      icon: <ArrowUpFromLine className="size-5" />,
    },
  }[type];

  if (!groupInfo || !groupFloors.length) return null;

  const handleNameChange = (floorNumber: number, value: string) => {
    setFloors((prev) =>
      prev.map((item) =>
        item.floorType === type && item.floorNumber === floorNumber
          ? { ...item, floorName: value }
          : item,
      ),
    );
  };

  return (
    <RaisedPanel className="min-w-0 flex-1 overflow-hidden p-0">
      {/* عنوان گروه */}
      <div className="flex items-center justify-between gap-2 px-4 py-3">
        <div className="flex items-center gap-2.5">
          <div className="flex size-9 items-center justify-center rounded-xl bg-primary/10 text-primary">
            {groupInfo.icon}
          </div>

          <span className="text-sm font-semibold">{groupInfo.title}</span>
        </div>

        <Badge variant="secondary" className="tabular-nums">
          {groupFloors.length}{" "}
          {groupFloors.length < 2 ? t("floor") : t("floors")}
        </Badge>
      </div>

      <div className="border-t border-border/50 px-3 py-2">
        {/* <div className="mb-4 flex items-center justify-center gap-2 rounded-lg bg-primary/5 px-3 py-2">
          <Info className="size-4 shrink-0 text-primary" />
          <p className="text-xs leading-6 text-primary">
            {t("floorList.editHint")}
          </p>
        </div> */}

        <div className="mb-4 flex items-start gap-2.5 rounded-lg border border-primary/15 bg-primary/[0.04] px-3 py-3">
          <div className="mt-0.5 flex size-7 shrink-0 items-center justify-center rounded-md bg-primary/10 text-primary">
            <PencilLine className="size-4" />
          </div>

          <div className="space-y-1">
            <p className="text-xs font-semibold text-foreground">
              {t("floorList.editTitle")}
            </p>
            <p className="text-xs leading-6 text-muted-foreground">
              {t("floorList.editHint")}
            </p>
          </div>
        </div>

        {/* عنوان ستون‌ها */}
        <div className="mb-1 grid grid-cols-[56px_minmax(0,1fr)] items-center gap-3 px-1">
          <span className="text-center text-[11px] text-muted-foreground">
            {t("floorList.physicalCode")}
          </span>

          <span className="px-3 text-xs text-muted-foreground">
            {t("floorList.displayName")}
          </span>
        </div>

        {/* ردیف طبقات */}
        <div className="divide-y divide-border/40">
          {groupFloors.map((floor) => (
            <div
              key={`${floor.floorType}-${floor.floorNumber}`}
              className="grid grid-cols-[56px_minmax(0,1fr)] items-center gap-3 py-1.5"
            >
              <div className="flex h-9 items-center justify-center rounded-lg bg-muted/70 px-1 text-xs font-semibold text-muted-foreground">
                {floor.floorCode}
              </div>

              <Input
                id={`floor-${floor.floorType}-${floor.floorNumber}`}
                name={`floor-${floor.floorType}-${floor.floorNumber}`}
                value={floor.floorName}
                onChange={(e) =>
                  handleNameChange(floor.floorNumber, e.target.value)
                }
                className="h-9 border-border/50 bg-background/50 text-sm shadow-none focus-visible:border-primary/50 focus-visible:ring-1"
              />
            </div>
          ))}
        </div>
      </div>
    </RaisedPanel>
  );
}
