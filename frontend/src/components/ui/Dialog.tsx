import React, { createContext, useContext, useState, useCallback, ReactNode } from 'react'
import { createPortal } from 'react-dom'
import { X } from 'lucide-react'
import { cn } from '@/lib/utils'

interface DialogContextValue {
  open: boolean
  onOpenChange: (open: boolean) => void
}

const DialogContext = createContext<DialogContextValue | null>(null)

export function useDialog() {
  const ctx = useContext(DialogContext)
  if (!ctx) return null
  return ctx
}

interface DialogProps {
  open?: boolean
  onOpenChange?: (open: boolean) => void
  children: ReactNode
}

function Dialog({ open: controlledOpen, onOpenChange, children }: DialogProps) {
  const [internalOpen, setInternalOpen] = useState(false)
  const open = controlledOpen ?? internalOpen
  const setOpen = useCallback(
    (o: boolean) => {
      onOpenChange?.(o)
      if (controlledOpen === undefined) setInternalOpen(o)
    },
    [controlledOpen, onOpenChange]
  )
  return (
    <DialogContext.Provider value={{ open, onOpenChange: setOpen }}>
      {children}
    </DialogContext.Provider>
  )
}

function DialogTrigger({
  asChild,
  children,
}: {
  asChild?: boolean
  children: ReactNode
}) {
  const ctx = useDialog()
  if (!ctx) return null
  if (asChild && React.isValidElement(children)) {
    return (
      <>
        {React.cloneElement(children as React.ReactElement<{ onClick?: () => void }>, {
          onClick: () => ctx.onOpenChange(true),
        })}
      </>
    )
  }
  return (
    <button type="button" onClick={() => ctx.onOpenChange(true)}>
      {children}
    </button>
  )
}

function DialogContent({
  className,
  children,
  title,
}: {
  className?: string
  children: ReactNode
  title?: string
}) {
  const ctx = useDialog()
  if (!ctx?.open) return null
  return createPortal(
    <div className="fixed inset-0 z-50 flex items-center justify-center">
      <div className="fixed inset-0 bg-black/50" onClick={() => ctx.onOpenChange(false)} />
      <div
        role="dialog"
        className={cn(
          'relative z-50 w-full max-w-lg rounded-lg border border-border bg-card p-6 shadow-lg',
          className
        )}
        onClick={(e) => e.stopPropagation()}
      >
        {title && (
          <div className="mb-4 flex items-center justify-between">
            <h2 className="text-lg font-semibold">{title}</h2>
            <button
              type="button"
              onClick={() => ctx.onOpenChange(false)}
              className="rounded-md p-1 hover:bg-muted"
            >
              <X className="h-5 w-5" />
            </button>
          </div>
        )}
        {children}
      </div>
    </div>,
    document.body
  )
}

export { Dialog, DialogTrigger, DialogContent }
