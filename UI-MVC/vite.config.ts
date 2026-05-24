import { UserConfig, defineConfig } from 'vite';
import glob from 'fast-glob'
import fs from 'fs';
import path from 'path';
import tailwindcss from '@tailwindcss/vite';

export default defineConfig(async () => {
    const files = fs.readdirSync('./Assets');
    const inputEntries = files
        .filter(file => file.endsWith('.ts'))
        .reduce((acc, file) => {
            const fileName = path.parse(file).name;
            acc[fileName] = path.join('./Assets', file);
            return acc;
        }, {} as Record<string, string>);

    const cssFiles = await glob('./Assets/css/**/*.css');
    cssFiles.forEach(file => {
        const relative = path.relative('./Assets/css', file);
        const name = relative.replace(/\\/g, '/').replace('.css', '');
        inputEntries[`css/${name}`] = file;
    });

    // Scan TS bestanden in subfolders (bv. js/Home/Index.ts)
    const tsFiles = await glob('./Assets/ts/**/*.ts');
    tsFiles.forEach(file => {
        const relative = path.relative('./Assets/js', file);
        const name = relative.replace(/\\/g, '/').replace('.ts', '');
        inputEntries[`js/${name}`] = file;
    });

    const config: UserConfig = {
        plugins: [
            tailwindcss()
        ],
        appType: 'custom',
        root: 'Assets',
        publicDir: 'public',
        build: {
            emptyOutDir: true,
            manifest: true,
            outDir: '../wwwroot',
            assetsDir: '',
            rollupOptions: {
                input: inputEntries
            },
        },
        server: {
            strictPort: true,
            cors: true,
            origin: "http://localtest.me:5000"
        },
        optimizeDeps: {
            include: []
        },
    }

    return config;
});