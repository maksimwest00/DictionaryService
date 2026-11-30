import { z } from "zod";

export const updateLocationRequestSchema = z.object({
  name: z.string().min(3).max(120),
  address: z.object({
    city: z.string().min(1),
    street: z.string().min(1),
    building: z.string().min(1),
    roomNumber: z.string(),
  }),
  timezone: z.string().min(1),
});

export type UpdateLocationFormValues = z.infer<
  typeof updateLocationRequestSchema
>;
