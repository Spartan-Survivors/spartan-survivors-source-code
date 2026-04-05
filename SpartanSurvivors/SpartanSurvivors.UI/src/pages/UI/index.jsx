import LevelCardComponent from "../../components/levelCardComponent";
import ProgressComponent from "../../components/progressComponent";
import RankCardComponent from "../../components/rankCardComponent";
import UpgradeCardComponent from "../../components/upgradeCardComponent";
import WeaponCardComponent from "../../components/weaponCardComponent";
import Select from '../../components/base/select.jsx';
import styles from "./index.module.css";

function UI() {

    const framerateOptions = [
        { name: 'Unlocked', value: 0 },
        { name: '30 FPS', value: 1 },
        { name: '60 FPS', value: 2 },
        { name: '120 FPS', value: 3 },
    ];

    const rankData = {
        ranks: [
            { StringID: "key1", Title: "Gunnery Sergeant", Sprite: "./img/placeholder-rank.png", TotalXP: 250, XP: 0, Progression: 0, Rewards: [
                { Name: '2 Spartan Points' },
                { Name: 'Grenades' },
            ]},
            { StringID: "key2", Title: "Gunnery Sergeant", Sprite: "./img/placeholder-rank.png",  Active: true, TotalXP: 250, XP: 125, Progression: 50, Rewards: [
                { Name: '2 Spartan Points' },
                { Name: 'Grenades' },
            ]},
            { StringID: "key3", Title: "Gunnery Sergeant", Sprite: "./img/placeholder-rank.png", TotalXP: 125, XP: 125, Progression: 100, Rewards: [
                { Name: '2 Spartan Points' },
                { Name: 'Grenades' },
            ]},
        ]
    };

    const upgradeData = {
        upgrades: [
            { StringID: "id1", Title: "Assault Rifle", Level: 0, MaxLevel: 3, SP: 1 },
            { StringID: "id2", Title: "Assault Rifle", Level: 1, MaxLevel: 3, SP: 1 },
            { StringID: "id3", Title: "Assault Rifle", Level: 3, MaxLevel: 3, SP: 1 },
        ],
    };

    return (
        <div className={styles.UI}>
            <section className={styles.section}>
                <div className={`${styles.grid7} ${styles.alignItemsCenter}`}>
                    <h1 class="hero">Hero</h1>
                    <h1>Heading 1</h1>
                    <h2>Heading 2</h2>
                    <h3>Heading 3</h3>
                    <h4>Heading 4</h4>
                    <h5>Heading 5</h5>
                    <h6>Heading 6</h6>
                </div>

                <div className={`${styles.grid3} mt-xl`}>
                    <div>
                        <div className="main-content">Main Content</div>
                        <div className="sub-content">Sub Content</div>
                        <div className="tiny-content">Tiny Content</div>
                    </div>

                    <div>
                        <div className="main-content b-800">Main Content Bold</div>
                        <div className="sub-content b-800">Sub Content Bold</div>
                        <div className="tiny-content b-800">Tiny Content Bold</div>
                    </div>
                </div>
            </section>

            <section className={styles.section}>
                <h1 className="uppercase mb-xxxl">Buttons</h1>

                <div className={styles.grid3}>
                    <div>
                        <button>Primary</button>
                        <br /> <br />
                        <button class="small">Primary</button>
                    </div>

                    <div>
                        <button class="secondary">Secondary</button>
                        <br /> <br />
                        <button class="secondary small">Secondary</button>
                    </div>

                    <div>
                        <button class="rounded">
                            <img alt="Settings" src="./icons/cog.svg" />
                        </button>
                        <br /> <br />
                        <button class="rounded small">
                            <img alt="Settings" src="./icons/cog.svg" />
                        </button>
                    </div>
                </div>
            </section>

            <section className={styles.section}>
                <h1 className="uppercase mb-xxxl">Inputs</h1>
                
                <div className={styles.grid3}>
                    <div>
                        <h2 className="uppercase mb-xl">Checkbox</h2>
                        <div className={styles.flex}>
                            <input type="checkbox" checked={true} />
                            <input type="checkbox" />
                        </div>
                    </div>
                    <div>
                        <h2 className="uppercase mb-xl">Radio</h2>
                        <input type="radio" checked={true} name="rad" />
                        <input type="radio" name="rad" />
                    </div>
                    <div>
                        <h2 className="uppercase mb-xl">Input Range</h2>
                        <input type="range" min="0" max="100" />
                    </div>
                    <div>
                        <h2 className="uppercase mb-xl">Progress</h2>
                        <ProgressComponent value={0} />
                        <br /> <br />
                        <ProgressComponent value={50} />
                        <br /> <br />
                        <ProgressComponent value={100} />
                    </div>
                    <div>
                        <h2 className="uppercase mb-xl">Select</h2>
                        <Select options={framerateOptions} onChange={() => {}} />
                    </div>
                </div>
            </section>

            <section className={styles.section}>
                <h1 className="uppercase mb-xxxl">Cards</h1>

                <div className={styles.grid3}>
                    <div>
                        <h2 className="uppercase mb-xl">Level card</h2>
                        <p>Don't represent exactly the mock up in term of proporsion for the height and width. It has some constraint when used inside the 'Flicking' component for the list effect like aspect ration to respect.</p>
                        <br/>
                        <LevelCardComponent index={0} latestUnlockedLevel={1} title="The Pillar of Autumn" desc="Escape intact as Covenant board your ship." StringId="abc" />
                        <br /> <br />
                        <LevelCardComponent index={5} latestUnlockedLevel={1} title="The Pillar of Autumn" desc="Escape intact as Covenant board your ship." StringId="abc" />
                    </div>
                    <div>
                        <h2 className="uppercase mb-xl">Weapon card</h2>
                        <WeaponCardComponent title="Weapon name" desc="Lorem ipsum" img="" onClick={() => {}} />
                    </div>
                    <div>
                        <h2 className="uppercase mb-xl">Rank card</h2>
                        {rankData.ranks.map(rank => (
                            <RankCardComponent key={rank.StringID} rank={rank} />
                        ))}
                    </div>
                    <div>
                        <h2 className="uppercase mb-xl">Upgrade card</h2>
                        {upgradeData.upgrades.map(item => (
                            <UpgradeCardComponent key={item.StringID} title={item.Title} desc="Add +5 damage" level={item.Level} maxLevel={item.MaxLevel} SP={item.SP} onClick={() => {}} />
                        ))}
                    </div>
                </div>
            </section>
        </div>
    );
}

export default UI;