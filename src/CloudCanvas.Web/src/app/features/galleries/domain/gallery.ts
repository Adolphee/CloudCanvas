import { Photo } from "../../photos/domain/photo";

export interface PhotoGallery {
    id: string;
    photos: Photo[];
    
}