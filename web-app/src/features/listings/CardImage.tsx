'use client'

import Image from "next/image";
import {clsx} from "cn";
import {useState} from "react";

type Props = {
    imageUrl: string;
    thumbnail?: boolean;
}
export default function CardImage({imageUrl, thumbnail = true}: Props) {
    const [isLoading, setIsloading] = useState(true);

    return (
        <Image src={imageUrl}
               alt='Car Image'
               height={thumbnail ? 400 : 1200}
               width={thumbnail ? 400 : 1200}
               className={clsx('object-cover duration-700 ease-in-out aspect-16 border-b border-muted-foreground/20'
                   , {
                       'opacity-0 scale-110': isLoading,
                       'opacity-100 scale-100': !isLoading,
                       'rounded-xl':!thumbnail
                   })}
               priority={true}
               sizes='(max-width:768px) 100vw, (max-width : 1200px) 50 vw, 33vw'
               onLoad={() => setIsloading(false)}
        />
    );
}