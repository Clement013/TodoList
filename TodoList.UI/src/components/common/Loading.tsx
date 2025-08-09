import React from 'react';
import { clsx } from 'clsx';

interface LoadingProps {
    size?: 'sm' | 'md' | 'lg';
    text?: string;
    className?: string;
}

export const Loading: React.FC<LoadingProps> = ({
    size = 'md',
    text,
    className,
}) => {
    const sizeClasses = {
        sm: 'h-4 w-4',
        md: 'h-8 w-8',
        lg: 'h-12 w-12',
    };

    return (
        <div className={clsx('flex flex-col items-center justify-center', className)}>
            <div
                className={clsx(
                    'animate-spin rounded-full border-4 border-gray-200 border-t-primary-600',
                    sizeClasses[size]
                )}
            />
            {text && (
                <p className="mt-2 text-sm text-gray-600">{text}</p>
            )}
        </div>
    );
};

// Fullscreen loading overlay
interface LoadingOverlayProps {
    text?: string;
}

export const LoadingOverlay: React.FC<LoadingOverlayProps> = ({ text }) => {
    return (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-white bg-opacity-75">
            <Loading size="lg" text={text} />
        </div>
    );
};