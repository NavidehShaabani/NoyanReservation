// "use client";

// import { Toaster as Sonner, type ToasterProps } from "sonner";

// export function Toaster(props: ToasterProps) {
//   return (
//     <Sonner
//       position="top-center"
//       richColors
//       closeButton
//       duration={3000}
//       {...props}
//     />
//   );
// }

"use client";

import { Toaster as Sonner, type ToasterProps } from "sonner";
import { CheckCircle2, XCircle } from "lucide-react";

export function Toaster(props: ToasterProps) {
  return (
    <Sonner
      {...props}
      position="top-center"
      dir="rtl"
      richColors={false}
      closeButton
      duration={3500}
      theme="system"
      icons={{
        success: <CheckCircle2 className="size-5 text-emerald-500" />,
        error: <XCircle className="size-5 text-rose-500" />,
      }}
      toastOptions={{
        classNames: {
          toast: `
            !relative !overflow-hidden !rounded-2xl
            !border !border-white/60
            !bg-white/35 !text-slate-800
            !shadow-[0_8px_32px_rgba(15,23,42,0.16)]
            !backdrop-blur-2xl
            !font-sans
            before:!pointer-events-none before:!absolute
            before:!inset-x-0 before:!top-0 before:!h-px
            before:!bg-white/90
            dark:!border-white/20 dark:!bg-slate-900/40
            dark:!text-slate-100
            dark:!shadow-[0_8px_32px_rgba(0,0,0,0.35)]
            dark:before:!bg-white/30
          `,
          title: "!text-sm !font-semibold !text-slate-800 dark:!text-white",
          description:
            "!text-xs !leading-6 !text-slate-600 dark:!text-slate-300",
          success: "!border-emerald-500/25",
          error: "!border-rose-500/25",
          warning: "!border-amber-500/25",
          info: "!border-sky-500/25",
          closeButton:
            "!rounded-full !border-0 !bg-black/5 !text-slate-500 hover:!bg-black/10 dark:!bg-white/10 dark:!text-slate-300 dark:hover:!bg-white/20",
        },
      }}
    />
  );
}
