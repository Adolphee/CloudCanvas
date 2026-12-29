export interface Photo {
    id: string;
    url: string;
    title: string;
    caption: string;
    smartCaption: string;
    tags: string[];
    smartTags: string[];
    galleryId: string;
    galleryName: string;
    username: string;
    timestamp: string;
    enableComments: true;
}

export type PhotoUpdate = Pick<Photo, 'caption' | 'title' | 'tags'>;