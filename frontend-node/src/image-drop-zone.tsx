import { memo, useCallback, useState } from 'react';
import { type IkonUiComponentResolver, type IkonUiModuleLoader, type IkonUiRegistry, type UiComponentRendererProps, useUiNode } from '@ikonai/sdk-react-ui';

type DropPayload = {
  fileName: string;
  mimeType: string;
  size: number;
  dataUrl: string;
};

const maxImageSide = 1600;
const jpegQuality = 0.84;

function readFileAsDataUrl(file: File | Blob): Promise<string> {
  return new Promise((resolve, reject) => {
    const reader = new FileReader();
    reader.onerror = () => reject(new Error('Could not read dropped image.'));
    reader.onload = () => resolve(String(reader.result ?? ''));
    reader.readAsDataURL(file);
  });
}

function loadImage(dataUrl: string): Promise<HTMLImageElement> {
  return new Promise((resolve, reject) => {
    const image = new Image();
    image.onload = () => resolve(image);
    image.onerror = () => reject(new Error('Could not decode dropped image.'));
    image.src = dataUrl;
  });
}

function dataUrlByteLength(dataUrl: string): number {
  const commaIndex = dataUrl.indexOf(',');
  const base64 = commaIndex >= 0 ? dataUrl.slice(commaIndex + 1) : dataUrl;
  return Math.floor((base64.length * 3) / 4);
}

async function prepareImageForDispatch(file: File): Promise<DropPayload> {
  const originalDataUrl = await readFileAsDataUrl(file);
  const image = await loadImage(originalDataUrl);
  const scale = Math.min(1, maxImageSide / Math.max(image.naturalWidth, image.naturalHeight));
  const width = Math.max(1, Math.round(image.naturalWidth * scale));
  const height = Math.max(1, Math.round(image.naturalHeight * scale));
  const canvas = document.createElement('canvas');
  canvas.width = width;
  canvas.height = height;

  const ctx = canvas.getContext('2d');
  if (!ctx) {
    throw new Error('Could not prepare dropped image.');
  }

  ctx.fillStyle = '#ffffff';
  ctx.fillRect(0, 0, width, height);
  ctx.drawImage(image, 0, 0, width, height);

  const dataUrl = canvas.toDataURL('image/jpeg', jpegQuality);
  const cleanName = file.name.replace(/\.[^.]+$/, '') || 'dropped-image';

  return {
    fileName: `${cleanName}.jpg`,
    mimeType: 'image/jpeg',
    size: dataUrlByteLength(dataUrl),
    dataUrl,
  };
}

const BrowserImageDropZoneRenderer = memo(function BrowserImageDropZoneRenderer({ nodeId, context, className }: UiComponentRendererProps) {
  const node = useUiNode(context.store, nodeId);
  const [dragging, setDragging] = useState(false);

  if (!node) return null;

  const onDropId = node.props?.['onDropId'] as string | undefined;
  const onStatusId = node.props?.['onStatusId'] as string | undefined;
  const disabled = Boolean(node.props?.['disabled']);

  const sendStatus = useCallback(
    (status: string) => {
      if (onStatusId) {
        void context.dispatchAction(onStatusId, { status });
      }
    },
    [context, onStatusId],
  );

  const processFile = useCallback(
    async (file: File | undefined) => {
      if (!file || disabled) return;

      if (!file.type.startsWith('image/')) {
        sendStatus(`Drop an image file, not ${file.name}`);
        return;
      }

      try {
        sendStatus(`Preparing ${file.name}`);
        const payload = await prepareImageForDispatch(file);
        sendStatus(`Uploading ${payload.fileName}`);

        if (onDropId) {
          await context.dispatchAction(onDropId, payload);
        }
      } catch (error) {
        sendStatus(error instanceof Error ? error.message : 'Drop failed.');
      }
    },
    [context, disabled, onDropId, sendStatus],
  );

  return (
    <div
      className={className}
      data-dragging={dragging ? 'true' : 'false'}
      role="button"
      tabIndex={disabled ? -1 : 0}
      onDragEnter={(event) => {
        event.preventDefault();
        event.stopPropagation();
        if (!disabled) {
          setDragging(true);
          sendStatus('Release to upload this image');
        }
      }}
      onDragOver={(event) => {
        event.preventDefault();
        event.stopPropagation();
        if (!disabled) event.dataTransfer.dropEffect = 'copy';
      }}
      onDragLeave={(event) => {
        event.preventDefault();
        event.stopPropagation();
        setDragging(false);
      }}
      onDrop={(event) => {
        event.preventDefault();
        event.stopPropagation();
        setDragging(false);
        void processFile(event.dataTransfer.files?.[0]);
      }}
      onPaste={(event) => {
        if (disabled) return;
        const file = Array.from(event.clipboardData.files).find((item) => item.type.startsWith('image/'));
        if (file) {
          event.preventDefault();
          void processFile(file);
        }
      }}
    >
      <div className="flex flex-col items-center gap-2 pointer-events-none">
        <div className="text-brand-primary text-sm font-semibold uppercase">Upload</div>
        <div className="font-medium text-primary">{dragging ? 'Release image to upload' : 'Drop product photo here'}</div>
        <div className="text-xs text-muted-foreground">Drop or paste here, or use the button below</div>
      </div>
    </div>
  );
});

export function createBrowserImageDropZoneResolver(): IkonUiComponentResolver {
  return (node) => {
    if (node.type !== 'browser-image-drop-zone') return undefined;
    return BrowserImageDropZoneRenderer;
  };
}

const loadBrowserImageDropZoneModule: IkonUiModuleLoader = () => [createBrowserImageDropZoneResolver()];

export function registerBrowserImageDropZoneModule(registry: IkonUiRegistry): void {
  registry.registerModule('browser-image-drop-zone', loadBrowserImageDropZoneModule);
}
