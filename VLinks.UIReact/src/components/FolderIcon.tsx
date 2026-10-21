import {
  Bookmark,
  BookOpen,
  Briefcase,
  Code,
  Cpu,
  FileText,
  Folder,
  Gamepad2,
  Globe,
  GraduationCap,
  Heart,
  House,
  Image as ImageIcon,
  Lightbulb,
  Link as LinkIcon,
  Music,
  Newspaper,
  Plane,
  ShoppingCart,
  Star,
  Terminal,
  Utensils,
  Video,
  Wrench,
} from 'lucide-react'
import type { LucideIcon } from 'lucide-react'

// Те же ключи, что FolderIcons.Allowed на сервере (VLinks.Domain/Constants/FolderIcons.cs).
export const FOLDER_ICONS: Record<string, LucideIcon> = {
  folder: Folder,
  star: Star,
  bookmark: Bookmark,
  'book-open': BookOpen,
  code: Code,
  terminal: Terminal,
  globe: Globe,
  newspaper: Newspaper,
  video: Video,
  music: Music,
  image: ImageIcon,
  'shopping-cart': ShoppingCart,
  briefcase: Briefcase,
  'graduation-cap': GraduationCap,
  heart: Heart,
  home: House,
  wrench: Wrench,
  'gamepad-2': Gamepad2,
  plane: Plane,
  utensils: Utensils,
  'file-text': FileText,
  link: LinkIcon,
  lightbulb: Lightbulb,
  cpu: Cpu,
}

export function FolderIcon({ icon, size = 16 }: { icon: string | null; size?: number }) {
  const Icon = (icon && FOLDER_ICONS[icon]) || Folder
  return <Icon size={size} aria-hidden="true" />
}
