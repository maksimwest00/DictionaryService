import type { Metadata } from "next";
import { LocationsList } from "@/features/locations-list";
import { CreateLocationDialog } from "@/features/create-location";

export const metadata: Metadata = {
  title: "Локации",
  description: "Список доступных локаций справочника",
};

export default function Page() {
  return (
    <main className="flex flex-col gap-6">
      <div className="flex items-start justify-between gap-4">
        <div className="flex flex-col gap-1">
          <h1 className="text-2xl font-semibold">Локации</h1>
          <p className="text-sm text-gray-500">
            Список доступных локаций: города, регионы и страны.
          </p>
        </div>
        <CreateLocationDialog />
      </div>

      <LocationsList />
    </main>
  );
}
