import { useEffect } from 'preact/hooks';
import { useFocusable, FocusContext, setFocus  } from '@noriginmedia/norigin-spatial-navigation';
import styles from "./index.module.css";

import Button from '../../components/base/button';
import { 
    loadSceneAction,
} from "../../helpers/api.js";
import globalStore from "../../globalStore";

function Credits() {
    const { focusKey, focusSelf } = useFocusable({
        isFocusBoundary: true,
        preferredChildFocusKey: 'BUTTON_FIRST'
    });

    const updateFocus = () => {
        const isKeyboardOrGamepad = globalStore.controlsType.value >= 1;

        if (isKeyboardOrGamepad) {
            setFocus('BUTTON_FIRST');
        } else {
            setFocus('__NO_FOCUS__'); // Clear library focus
            if (document.activeElement) {
                document.activeElement.blur(); // Clear DOM focus
            }
        }
    };

    useEffect(() => {
        updateFocus();
    }, [focusSelf, globalStore.controlsType.value]);

    return (
        <div className={`${styles.creditMenu}`}>
            <div className={`slide-in-top ${styles.topBar}`}></div>

            <FocusContext.Provider value={focusKey}>
                <h1 className="text-center text-primary mt-xxxl">CREDITS</h1>
                <div className="separator mt-l"></div>

                <div className={styles.creditListWrapper}>
                    <div className={styles.creditList}>
                        <img alt="Spartan Survivors" src="./img/logo.svg" draggable={false} className={styles.logo} />

                        <h1 className="text-primary mt-xxxl mb-m">Spartan Survivors</h1>
                        <h3 className="text-color-primary">A game by Bathrobe & Aubega</h3>

                        <h1 className="text-primary mt-xxxl mb-m">Game Director & Designer</h1>
                        <h3 className="text-color-primary">Juan Guillot Gonzalez</h3>

                        <h1 className="text-primary mt-xxxl mb-m">Lead Engine & Software Engineer</h1>
                        <h3 className="text-color-primary">Gaëtan Dezeiraud</h3>

                        <h1 className="text-primary mt-xxxl mb-m">Special thanks to</h1>
                        <h3 className="text-color-primary mb-m">Laper Larden</h3>
                        <h3 className="text-color-primary mb-m">Agoat</h3>
                        <h3 className="text-color-primary mb-m">Jbn0s0rus</h3>
                        <h3 className="text-color-primary mb-m">Ace Party</h3>
                        <h3 className="text-color-primary mb-m">Vico</h3>
                        <h3 className="text-color-primary mb-m">Machoc57</h3>
                        <h3 className="text-color-primary mb-m">DarkTireAnus</h3>
                        <h3 className="text-color-primary mb-m">Inikaa</h3>
                        <h3 className="text-color-primary mb-m">Bifteck66</h3>
                        <h3 className="text-color-primary mb-m">Aragorn</h3>
                        <h3 className="text-color-primary">KingOppaiDragon</h3>

                        <h1 className="text-primary mt-xxxl mb-m">Legal informations</h1>
                        <h3 className="text-color-primary">
                            The Halo video game franchise © Microsoft Corporation. Spartan Survivors was created under Microsoft's "Game Content Usage Rules" using assets from the Halo video game franchise, and it is not endorsed by or affiliated with Microsoft.<br/><br/>
                            Spartan Survivors is not affiliated with Microsoft Corporation or Xbox in any way. All Xbox & Microsoft related logos, trademarks, and images are the property of their respective owners.<br/><br/>
                            Spartan Survivors is created under the Xbox Game Content Usages Rules<br/>https://www.xbox.com/developers/rules
                        </h3>

                        <h1 className="text-primary mt-xxxl mb-m">Third-party libraries</h1>
                            <h3 className="text-color-primary mb-m">KNI</h3>
                            <div className={`${styles.license} tiny-content text-color-primary`}>
                                {`Microsoft Public License (Ms-PL)
Kni - Copyright © 2014-2025 Nick Kastellanos

-------------------------------------------------------------------------------

Microsoft Public License (Ms-PL)
MonoGame - Copyright © 2009-2021 The MonoGame Team

All rights reserved.

This license governs use of the accompanying software. If you use the software,
you accept this license. If you do not accept the license, do not use the
software.

1. Definitions

The terms "reproduce," "reproduction," "derivative works," and "distribution"
have the same meaning here as under U.S. copyright law.

A "contribution" is the original software, or any additions or changes to the
software.

A "contributor" is any person that distributes its contribution under this
license.

"Licensed patents" are a contributor's patent claims that read directly on its
contribution.

2. Grant of Rights

(A) Copyright Grant- Subject to the terms of this license, including the
license conditions and limitations in section 3, each contributor grants you a
non-exclusive, worldwide, royalty-free copyright license to reproduce its
contribution, prepare derivative works of its contribution, and distribute its
contribution or any derivative works that you create.

(B) Patent Grant- Subject to the terms of this license, including the license
conditions and limitations in section 3, each contributor grants you a
non-exclusive, worldwide, royalty-free license under its licensed patents to
make, have made, use, sell, offer for sale, import, and/or otherwise dispose of
its contribution in the software or derivative works of the contribution in the
software.

3. Conditions and Limitations

(A) No Trademark License- This license does not grant you rights to use any
contributors' name, logo, or trademarks.

(B) If you bring a patent claim against any contributor over patents that you
claim are infringed by the software, your patent license from such contributor
to the software ends automatically.

(C) If you distribute any portion of the software, you must retain all
copyright, patent, trademark, and attribution notices that are present in the
software.

(D) If you distribute any portion of the software in source code form, you may
do so only under this license by including a complete copy of this license with
your distribution. If you distribute any portion of the software in compiled or
object code form, you may only do so under a license that complies with this
license.

(E) The software is licensed "as-is." You bear the risk of using it. The
contributors give no express warranties, guarantees or conditions. You may have
additional consumer rights under your local laws which this license cannot
change. To the extent permitted under your local laws, the contributors exclude
the implied warranties of merchantability, fitness for a particular purpose and
non-infringement.

-------------------------------------------------------------------------------

The MIT License (MIT)
Portions Copyright © The Mono.Xna Team

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in
all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
THE SOFTWARE.
                                
                                `}
                            </div>

                            <h3 className="text-color-primary mb-m">MonoGame.Extended</h3>
                            <div className={`${styles.license} tiny-content text-color-primary`}>{`The MIT License (MIT)

Copyright (c) 2015-2024:
- Dylan Wilson (https://github.com/dylanwilson80)
- Lucas Girouard-Stranks (https://github.com/lithiumtoast)
- Christopher Whitley (https://github.com/aristurtledev)

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
                            `}</div>

                            <h3 className="text-color-primary mb-m">DotnetRuntimeBootstrapper</h3>
                            <div className={`${styles.license} tiny-content text-color-primary`}>{`MIT License

Copyright (c) 2021-2024 Oleksii Holub

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
                            `}</div>

                            <h3 className="text-color-primary mb-m">Newtonsoft.Json</h3>
                            <div className={`${styles.license} tiny-content text-color-primary`}>{`The MIT License (MIT)

Copyright (c) 2007 James Newton-King

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
                            `}</div>

                            <h3 className="text-color-primary mb-m">Aether.Physics2D</h3>
                            <div className={`${styles.license} tiny-content text-color-primary`}>{`Microsoft Permissive License (Ms-PL) v1.1
Microsoft Permissive License (Ms-PL)

This license governs use of the accompanying software. If you use the software, you accept this license. If you do not accept the license, do not use the software.

1. Definitions

The terms "reproduce," "reproduction," "derivative works," and "distribution" have the same meaning here as under U.S. copyright law.

A "contribution" is the original software, or any additions or changes to the software.

A "contributor" is any person that distributes its contribution under this license.

"Licensed patents" are a contributor's patent claims that read directly on its contribution.

2. Grant of Rights

(A) Copyright Grant- Subject to the terms of this license, including the license conditions and limitations in section 3, each contributor grants you a non-exclusive, worldwide, royalty-free copyright license to reproduce its contribution, prepare derivative works of its contribution, and distribute its contribution or any derivative works that you create.

(B) Patent Grant- Subject to the terms of this license, including the license conditions and limitations in section 3, each contributor grants you a non-exclusive, worldwide, royalty-free license under its licensed patents to make, have made, use, sell, offer for sale, import, and/or otherwise dispose of its contribution in the software or derivative works of the contribution in the software.

3. Conditions and Limitations

(A) No Trademark License- This license does not grant you rights to use any contributors' name, logo, or trademarks.

(B) If you bring a patent claim against any contributor over patents that you claim are infringed by the software, your patent license from such contributor to the software ends automatically.

(C) If you distribute any portion of the software, you must retain all copyright, patent, trademark, and attribution notices that are present in the software.

(D) If you distribute any portion of the software in source code form, you may do so only under this license by including a complete copy of this license with your distribution. If you distribute any portion of the software in compiled or object code form, you may only do so under a license that complies with this license.

(E) The software is licensed "as-is." You bear the risk of using it. The contributors give no express warranties, guarantees or conditions. You may have additional consumer rights under your local laws which this license cannot change. To the extent permitted under your local laws, the contributors exclude the implied warranties of merchantability, fitness for a particular purpose and non-infringement.
                            `}</div>

                    </div>
                </div>
            </FocusContext.Provider>

            <div className={`slide-in-bottom-bar ${styles.bottomBar}`}>
                <Button className={`rounded secondary ${styles.backBtn}`} onClick={() => loadSceneAction('MainMenu')}>
                    <img alt="Back" src="./icons/chevron-left.svg" />
                </Button>
            </div>
        </div>
    );
}

export default Credits;