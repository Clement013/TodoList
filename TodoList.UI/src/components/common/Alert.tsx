import React, { useState, useEffect, useCallback } from 'react';
import { clsx } from 'clsx';
import { AlertCircle, CheckCircle, Info, X, XCircle } from 'lucide-react';

interface AlertProps {
    type?: 'success' | 'error' | 'warning' | 'info';
    title?: string;
    message: string;
    onClose?: () => void;
    className?: string;
    autoClose?: boolean;
    key?: string;
}

export const Alert: React.FC<AlertProps> = ({
    type = 'info',
    title,
    message,
    onClose,
    className,
    key = '',
    autoClose = false
}) => {
    const [fadeOut, setFadeOut] = useState(false);

    const typeConfig = {
        success: {
            bgColor: 'bg-success-50',
            textColor: 'text-success-800',
            iconColor: 'text-success-600',
            icon: CheckCircle,
        },
        error: {
            bgColor: 'bg-danger-50',
            textColor: 'text-danger-800',
            iconColor: 'text-danger-600',
            icon: XCircle,
        },
        warning: {
            bgColor: 'bg-yellow-50',
            textColor: 'text-yellow-800',
            iconColor: 'text-yellow-600',
            icon: AlertCircle,
        },
        info: {
            bgColor: 'bg-primary-50',
            textColor: 'text-primary-800',
            iconColor: 'text-primary-600',
            icon: Info,
        },
    };

    const config = typeConfig[type];
    const Icon = config.icon;

    const handleClose = useCallback(() => {
        setFadeOut(true);
        setTimeout(() => {
            onClose?.();
        }, 500); // match fadeOut animation duration
    }, [onClose]);

    // Auto close functionality
    useEffect(() => {
        if (autoClose) {
            //setFadeOut(false); // reset fade on new message
            const timer = setTimeout(() => {
                handleClose();
            }, 3000); // auto close after 3 seconds
            return () => clearTimeout(timer);
        }
    }, [autoClose, handleClose, key]);

    return (
        <div
            className={clsx(
                'rounded-md p-4',
                fadeOut ? 'animate-fade-out' : 'animate-fade-in',
                config.bgColor,
                className
            )}
        >
            <div className="flex">
                <div className="flex-shrink-0">
                    <Icon className={clsx('h-5 w-5', config.iconColor)} />
                </div>
                <div className="ml-3 flex-1">
                    {title && (
                        <h3 className={clsx('text-sm font-medium', config.textColor)}>
                            {title}
                        </h3>
                    )}
                    <div className={clsx('text-sm', config.textColor, title && 'mt-1')}>
                        {message}
                    </div>
                </div>
                {onClose && (
                    <div className="ml-auto pl-3">
                        <div className="-mx-1.5 -my-1.5">
                            <button
                                onClick={handleClose}
                                className={clsx(
                                    'inline-flex rounded-md p-1.5 focus:outline-none focus:ring-2 focus:ring-offset-2 hover:opacity-75',
                                    config.textColor
                                )}
                            >
                                <X className="h-5 w-5" />
                            </button>
                        </div>
                    </div>
                )}
            </div>
        </div>
    );
};