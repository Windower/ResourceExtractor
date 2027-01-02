using System.Collections.Generic;

namespace ResourceExtractor.Models.Abilities;

public class JobAbility(int id) : Ability(id) {
	public const int Limit = 0x0600;
	public const int Offset = 0x0200;

	[FieldInfo]
	public sealed override AbilityType Type { get; set; }
	[FieldInfo]
	public sealed override short MpCost { get; set; }
	[FieldInfo]
	public sealed override short RecastId { get; set; }
	[FieldInfo]
	public sealed override short TpCost { get; set; }
	[FieldInfo]
	public sealed override string Prefix { get; set; }

	[FieldInfo]
	public int? Duration { get; set; }
	[FieldInfo]
	public int? Status { get; set; }
	[FieldInfo]
	public string SkillchainA { get; set; }
	[FieldInfo]
	public string SkillchainB { get; set; }
	[FieldInfo]
	public string SkillchainC { get; set; }

	public static JobAbility GetBase(int id) =>
		Fixes.TryGetValue(id, out var fix) ? fix : new(id);

	private static readonly Dictionary<int, JobAbility> Fixes = new() {
		[16] = new(16) { Duration = 45, Status = 44 }, // Mighty Strikes
		[17] = new(17) { Duration = 45, Status = 46 }, // Hundred Fists
		[19] = new(19) { Duration = 60, Status = 47 }, // Manafont
		[20] = new(20) { Duration = 60, Status = 48 }, // Chainspell
		[21] = new(21) { Duration = 30, Status = 49 }, // Perfect Dodge
		[22] = new(22) { Duration = 30, Status = 50 }, // Invincible
		[23] = new(23) { Duration = 30, Status = 51 }, // Blood Weapon
		[25] = new(25) { Duration = 180, Status = 52 }, // Soul Voice
		[27] = new(27) { Duration = 30, Status = 54 }, // Meikyo Shisui
		[29] = new(29) { Duration = 60, Status = 126 }, // Spirit Surge
		[30] = new(30) { Duration = 180, Status = 55 }, // Astral Flow
		[31] = new(31) { Duration = 180, Status = 56 }, // Berserk
		[32] = new(32) { Duration = 30, Status = 68 }, // Warcry
		[33] = new(33) { Duration = 180, Status = 57 }, // Defender
		[34] = new(34) { Duration = 180, Status = 58 }, // Aggressor
		[36] = new(36) { Duration = 30, Status = 59 }, // Focus
		[37] = new(37) { Duration = 30, Status = 60 }, // Dodge
		[40] = new(40) { Duration = 300, Status = 61 }, // Counterstance
		[42] = new(42) { Duration = 30, Status = 32 }, // Flee
		[44] = new(44) { Duration = 60, Status = 65 }, // Sneak Attack
		[47] = new(47) { Duration = 180, Status = 74 }, // Holy Circle
		[48] = new(48) { Duration = 30, Status = 62 }, // Sentinel
		[49] = new(49) { Duration = 60, Status = 63 }, // Souleater
		[50] = new(50) { Duration = 180, Status = 75 }, // Arcane Circle
		[51] = new(51) { Duration = 180, Status = 64 }, // Last Resort
		[57] = new(57) { Duration = 30, Status = 11 }, // Shadowbind
		[59] = new(59) { Duration = 60, Status = 72 }, // Sharpshot
		[60] = new(60) { Duration = 60, Status = 73 }, // Barrage
		[62] = new(62) { Duration = 30, Status = 67 }, // Third Eye
		[64] = new(64) { Duration = 180, Status = 117 }, // Warding Circle
		[65] = new(65) { Duration = 180, Status = 118 }, // Ancient Circle
		[74] = new(74) { Duration = 60, Status = 78 }, // Divine Seal
		[75] = new(75) { Duration = 60, Status = 79 }, // Elemental Seal
		[76] = new(76) { Duration = 60, Status = 87 }, // Trick Attack
		[79] = new(79) { Duration = 15, Status = 114 }, // Cover
		[86] = new(86) { Duration = 60, Status = 115 }, // Unlimited Shot
		[92] = new(92) { Duration = 30, Status = 93 }, // Rampart
		[93] = new(93) { Duration = 30, Status = 163 }, // Azure Lore
		[94] = new(94) { Duration = 30, Status = 164 }, // Chain Affinity
		[95] = new(95) { Duration = 30, Status = 165 }, // Burst Affinity
		[98] = new(98) { Duration = 300, Status = 310 }, // Fighter's Roll
		[99] = new(99) { Duration = 300, Status = 311 }, // Monk's Roll
		[100] = new(100) { Duration = 300, Status = 312 }, // Healer's Roll
		[101] = new(101) { Duration = 300, Status = 313 }, // Wizard's Roll
		[102] = new(102) { Duration = 300, Status = 314 }, // Warlock's Roll
		[103] = new(103) { Duration = 300, Status = 315 }, // Rogue's Roll
		[104] = new(104) { Duration = 300, Status = 316 }, // Gallant's Roll
		[105] = new(105) { Duration = 300, Status = 317 }, // Chaos Roll
		[106] = new(106) { Duration = 300, Status = 318 }, // Beast Roll
		[107] = new(107) { Duration = 300, Status = 319 }, // Choral Roll
		[108] = new(108) { Duration = 300, Status = 320 }, // Hunter's Roll
		[109] = new(109) { Duration = 300, Status = 321 }, // Samurai Roll
		[110] = new(110) { Duration = 300, Status = 322 }, // Ninja Roll
		[111] = new(111) { Duration = 300, Status = 323 }, // Drachen Roll
		[112] = new(112) { Duration = 300, Status = 324 }, // Evoker's Roll
		[113] = new(113) { Duration = 300, Status = 325 }, // Magus's Roll
		[114] = new(114) { Duration = 300, Status = 326 }, // Corsair's Roll
		[115] = new(115) { Duration = 300, Status = 327 }, // Puppet Roll
		[116] = new(116) { Duration = 300, Status = 328 }, // Dancer's Roll
		[117] = new(117) { Duration = 300, Status = 329 }, // Scholar's Roll
		[118] = new(118) { Duration = 300, Status = 330 }, // Bolter's Roll
		[119] = new(119) { Duration = 300, Status = 331 }, // Caster's Roll
		[120] = new(120) { Duration = 300, Status = 332 }, // Courser's Roll
		[121] = new(121) { Duration = 300, Status = 333 }, // Blitzer's Roll
		[122] = new(122) { Duration = 300, Status = 334 }, // Tactician's Roll
		[135] = new(135) { Duration = 180, Status = 166 }, // Overdrive
		[149] = new(149) { Duration = 60, Status = 340 }, // Warrior's Charge
		[150] = new(150) { Duration = 30, Status = 232 }, // Tomahawk
		[151] = new(151) { Duration = 180, Status = 88 }, // Mantra
		[152] = new(152) { Duration = 180, Status = 341 }, // Formless Strikes
		[155] = new(155) { Duration = 60, Status = 342 }, // Assassin's Charge
		[156] = new(156) { Duration = 60, Status = 343 }, // Feint
		[157] = new(157) { Duration = 60, Status = 344 }, // Fealty
		[159] = new(159) { Duration = 60, Status = 345 }, // Dark Seal
		[160] = new(160) { Duration = 180, Status = 346 }, // Diabolic Eye
		[162] = new(162) { Duration = 180, Status = 349 }, // Killer Instinct
		[163] = new(163) { Duration = 60, Status = 347 }, // Nightingale
		[164] = new(164) { Duration = 60, Status = 348 }, // Troubadour
		[165] = new(165) { Duration = 60, Status = 350 }, // Stealth Shot
		[166] = new(166) { Duration = 60, Status = 351 }, // Flashy Shot
		[169] = new(169) { Duration = 180 }, // Deep Breathing
		[170] = new(170) { Duration = 30, Status = 149 }, // Angon
		[171] = new(171) { Duration = 60, Status = 352 }, // Sange
		[173] = new(173) { Duration = 300, Status = 353 }, // Hasso
		[174] = new(174) { Duration = 300, Status = 354 }, // Seigan
		[175] = new(175) { Duration = 60, Status = 355 }, // Convergence
		[176] = new(176) { Duration = 60, Status = 356 }, // Diffusion
		[177] = new(177) { Duration = 60, Status = 357 }, // Snake Eye
		[181] = new(181) { Duration = 60, Status = 376 }, // Trance
		[184] = new(184) { Duration = 90, Status = 368 }, // Drain Samba
		[185] = new(185) { Duration = 90, Status = 368 }, // Drain Samba II
		[186] = new(186) { Duration = 90, Status = 368 }, // Drain Samba III
		[187] = new(187) { Duration = 90, Status = 369 }, // Aspir Samba
		[188] = new(188) { Duration = 90, Status = 369 }, // Aspir Samba II
		[189] = new(189) { Duration = 90, Status = 370 }, // Haste Samba
		[196] = new(196) { Duration = 180 }, // Spectral Jig
		[197] = new(197) { Duration = 120, Status = 176 }, // Chocobo Jig
		[201] = new(201) { Duration = 60, Status = 386 }, // Quickstep
		[202] = new(202) { Duration = 60, Status = 391 }, // Box Step
		[203] = new(203) { Duration = 60, Status = 396 }, // Stutter Step
		[208] = new(208) { Duration = 60, Status = 375 }, // Building Flourish
		[209] = new(209) { Duration = 10 }, // Wild Flourish
		[210] = new(210) { Duration = 180, Status = 377 }, // Tabula Rasa
		[211] = new(211) { Duration = 7200, Status = 358 }, // Light Arts
		[212] = new(212) { Duration = 7200, Status = 359 }, // Dark Arts
		[224] = new(224) { Duration = 7200, Status = 371 }, // Velocity Shot
		[226] = new(226) { Duration = 180, Status = 405 }, // Retaliation
		[227] = new(227) { Duration = 60, Status = 406 }, // Footwork
		[229] = new(229) { Duration = 60, Status = 409 }, // Pianissimo
		[233] = new(233) { Duration = 7200, Status = 187 }, // Sublimation
		[234] = new(234) { Status = 401 }, // Addendum: White
		[235] = new(235) { Status = 402 }, // Addendum: Black
		[237] = new(237) { Duration = 300, Status = 410 }, // Saber Dance
		[238] = new(238) { Duration = 300, Status = 411 }, // Fan Dance
		[244] = new(244) { Duration = 60, Status = 416 }, // Enlightenment
		[245] = new(245) { Duration = 7200, Status = 417 }, // Afflatus Solace
		[246] = new(246) { Duration = 7200, Status = 418 }, // Afflatus Misery
		[247] = new(247) { Duration = 7200, Status = 419 }, // Composure
		[248] = new(248) { Duration = 300, Status = 420 }, // Yonin
		[249] = new(249) { Duration = 300, Status = 421 }, // Innin
		[252] = new(252) { Duration = 300, Status = 435 }, // Restraint
		[253] = new(253) { Duration = 30, Status = 436 }, // Perfect Counter
		[254] = new(254) { Duration = 300, Status = 437 }, // Mana Wall
		[255] = new(255) { Duration = 60, Status = 438 }, // Divine Emblem
		[256] = new(256) { Duration = 60, Status = 439 }, // Nether Void
		[257] = new(257) { Duration = 90, Status = 433 }, // Double Shot
		[258] = new(258) { Duration = 60, Status = 440 }, // Sengikori
		[259] = new(259) { Duration = 60, Status = 441 }, // Futae
		[261] = new(261) { Duration = 30, Status = 442 }, // Presto
		[264] = new(264) { Duration = 60, Status = 443 }, // Climactic Flourish
		[267] = new(267) { Duration = 30, Status = 460 }, // Blood Rage
		[269] = new(269) { Duration = 180, Status = 461 }, // Impetus
		[270] = new(270) { Duration = 60, Status = 453 }, // Divine Caress
		[271] = new(271) { Duration = 60, Status = 477 }, // Sacrosanctity
		[273] = new(273) { Duration = 60, Status = 229 }, // Manawell
		[274] = new(274) { Duration = 60, Status = 454 }, // Saboteur
		[275] = new(275) { Duration = 60, Status = 230 }, // Spontaneity
		[276] = new(276) { Duration = 60, Status = 462 }, // Conspirator
		[277] = new(277) { Duration = 180, Status = 463 }, // Sepulcher
		[278] = new(278) { Duration = 60, Status = 478 }, // Palisade
		[279] = new(279) { Duration = 180, Status = 464 }, // Arcane Crest
		[280] = new(280) { Duration = 180, Status = 479 }, // Scarlet Delirium
		[283] = new(283) { Duration = 60, Status = 455 }, // Tenuto
		[284] = new(284) { Duration = 60, Status = 231 }, // Marcato
		[286] = new(286) { Duration = 180, Status = 482 }, // Decoy Shot
		[287] = new(287) { Duration = 180, Status = 465 }, // Hamanoha
		[288] = new(288) { Duration = 60, Status = 483 }, // Hagakure
		[291] = new(291) { Duration = 60, Status = 484 }, // Issekigan
		[292] = new(292) { Duration = 180, Status = 466 }, // Dragon Breaker
		[297] = new(297) { Duration = 60, Status = 457 }, // Efflux
		[298] = new(298) { Duration = 60, Status = 485 }, // Unbridled Learning
		[301] = new(301) { Duration = 90, Status = 467 }, // Triple Shot
		[302] = new(302) { Duration = 300, Status = 335 }, // Allies' Roll
		[303] = new(303) { Duration = 300, Status = 336 }, // Miser's Roll
		[304] = new(304) { Duration = 300, Status = 337 }, // Companion's Roll
		[305] = new(305) { Duration = 300, Status = 338 }, // Avenger's Roll
		[312] = new(312) { Duration = 60, Status = 448 }, // Feather Step
		[313] = new(313) { Duration = 60, Status = 468 }, // Striking Flourish
		[314] = new(314) { Duration = 60, Status = 472 }, // Ternary Flourish
		[320] = new(320) { Duration = 60 }, // Konzen-ittai
		[321] = new(321) { Duration = 30 }, // Bully
		[323] = new(323) { Duration = 30, Status = 490 }, // Brazen Rush
		[324] = new(324) { Duration = 30, Status = 491 }, // Inner Strength
		[325] = new(325) { Duration = 30, Status = 492 }, // Asylum
		[326] = new(326) { Duration = 60, Status = 493 }, // Subtle Sorcery
		[327] = new(327) { Duration = 60, Status = 494 }, // Stymie
		[329] = new(329) { Duration = 30, Status = 496 }, // Intervene
		[330] = new(330) { Duration = 30, Status = 497 }, // Soul Enslavement
		[331] = new(331) { Duration = 60, Status = 498 }, // Unleash
		[332] = new(332) { Duration = 180, Status = 499 }, // Clarion Call
		[333] = new(333) { Duration = 60, Status = 500 }, // Overkill
		[334] = new(334) { Duration = 45, Status = 501 }, // Yaegasumi
		[335] = new(335) { Duration = 45, Status = 502 }, // Mikage
		[336] = new(336) { Duration = 30, Status = 503 }, // Fly High
		[337] = new(337) { Duration = 30, Status = 504 }, // Astral Conduit
		[338] = new(338) { Duration = 60, Status = 505 }, // Unbridled Wisdom
		[341] = new(341) { Duration = 30, Status = 507 }, // Grand Pas
		[343] = new(343) { Duration = 180, Status = 513 }, // Bolster
		[348] = new(348) { Duration = 60, Status = 517 }, // Collimated Fervor
		[350] = new(350) { Duration = 60, Status = 569 }, // Blaze of Glory
		[351] = new(351) { Duration = 60, Status = 518 }, // Dematerialize
		[352] = new(352) { Duration = 60, Status = 59 }, // Theurgic Focus
		[356] = new(356) { Duration = 30, Status = 522 }, // Elemental Sforzo
		[358] = new(358) { Duration = 300, Status = 523 }, // Ignis
		[359] = new(359) { Duration = 300, Status = 524 }, // Gelus
		[360] = new(360) { Duration = 300, Status = 525 }, // Flabra
		[361] = new(361) { Duration = 300, Status = 526 }, // Tellus
		[362] = new(362) { Duration = 300, Status = 527 }, // Sulpor
		[363] = new(363) { Duration = 300, Status = 528 }, // Unda
		[364] = new(364) { Duration = 300, Status = 529 }, // Lux
		[365] = new(365) { Duration = 300, Status = 530 }, // Tenebrae
		[366] = new(366) { Duration = 120, Status = 531 }, // Vallation
		[367] = new(367) { Duration = 120, Status = 532 }, // Swordplay
		[369] = new(369) { Duration = 120, Status = 533 }, // Pflug
		[370] = new(370) { Duration = 60, Status = 534 }, // Embolden
		[371] = new(371) { Duration = 180, Status = 535 }, // Valiance
		[372] = new(372) { Duration = 60, Status = 536 }, // Gambit
		[373] = new(373) { Duration = 10, Status = 537 }, // Liement
		[374] = new(374) { Duration = 30, Status = 152 }, // One for All
		[375] = new(375) { Duration = 30, Status = 571 }, // Rayke
		[376] = new(376) { Duration = 90, Status = 570 }, // Battuta
		[377] = new(377) { Duration = 60, Status = 508 }, // Widened Compass
		[378] = new(378) { Duration = 30, Status = 509 }, // Odyllic Subterfuge
		[381] = new(381) { Duration = 120, Status = 176 }, // Chocobo Jig II
		[384] = new(384) { Duration = 60, Status = 582 }, // Contradance
		[385] = new(385) { Duration = 60, Status = 583 }, // Apogee
		[386] = new(386) { Duration = 60, Status = 584 }, // Entrust
		[388] = new(388) { Duration = 60, Status = 598 }, // Cascade
		[389] = new(389) { Duration = 60, Status = 599 }, // Consume Mana
		[390] = new(390) { Duration = 300, Status = 339 }, // Naturalist's Roll
		[391] = new(391) { Duration = 300, Status = 600 }, // Runeist's Roll
		[392] = new(392) { Duration = 60, Status = 601 }, // Crooked Cards
		[394] = new(394) { Duration = 180, Status = 621 }, // Majesty
		[513] = new(513) { SkillchainA = "Transfixion", SkillchainB = "", SkillchainC = "" }, // Poison Nails
		[514] = new(514) { Duration = 180, Status = 154 }, // Shining Ruby
		[516] = new(516) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Meteorite
		[518] = new(518) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Searing Light
		[519] = new(519) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Holy Mist
		[521] = new(521) { SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Regal Scratch
		[524] = new(524) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Level ? Holy
		[526] = new(526) { Duration = 3600, Status = 113 }, // Reraise II
		[527] = new(527) { Duration = 3600, Status = 113 }, // Altana's Favor
		[528] = new(528) { SkillchainA = "Compression", SkillchainB = "", SkillchainC = "" }, // Moonlit Charge
		[529] = new(529) { SkillchainA = "Transfixion", SkillchainB = "", SkillchainC = "" }, // Crescent Fang
		[532] = new(532) { Duration = 180 }, // Ecliptic Growl
		[533] = new(533) { Duration = 180 }, // Ecliptic Howl
		[534] = new(534) { SkillchainA = "Gravitation", SkillchainB = "Scission", SkillchainC = "" }, // Eclipse Bite
		[536] = new(536) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Howling Moon
		[537] = new(537) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Lunar Bay
		[538] = new(538) { Duration = 60 }, // Heavenward Howl
		[539] = new(539) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Impact
		[544] = new(544) { SkillchainA = "Liquefaction", SkillchainB = "", SkillchainC = "" }, // Punch
		[545] = new(545) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Fire II
		[546] = new(546) { SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Burning Strike
		[547] = new(547) { SkillchainA = "Compression", SkillchainB = "", SkillchainC = "" }, // Double Punch
		[548] = new(548) { Duration = 60, Status = 68 }, // Crimson Howl
		[549] = new(549) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Fire IV
		[550] = new(550) { SkillchainA = "Fusion", SkillchainB = "Reverberation", SkillchainC = "" }, // Flaming Crush
		[551] = new(551) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Meteor Strike
		[552] = new(552) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Inferno
		[553] = new(553) { Duration = 60, Status = 94 }, // Inferno Howl
		[554] = new(554) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Conflag Strike
		[560] = new(560) { SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Rock Throw
		[561] = new(561) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Stone II
		[562] = new(562) { SkillchainA = "Reverberation", SkillchainB = "", SkillchainC = "" }, // Rock Buster
		[563] = new(563) { SkillchainA = "Induration", SkillchainB = "", SkillchainC = "" }, // Megalith Throw
		[564] = new(564) { Duration = 900, Status = 37 }, // Earthen Ward
		[565] = new(565) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Stone IV
		[566] = new(566) { SkillchainA = "Gravitation", SkillchainB = "Induration", SkillchainC = "" }, // Mountain Buster
		[567] = new(567) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Geocrush
		[568] = new(568) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Earthen Fury
		[569] = new(569) { Duration = 60, Status = 458 }, // Earthen Armor
		[570] = new(570) { SkillchainA = "Gravitation", SkillchainB = "Scission", SkillchainC = "" }, // Crag Throw
		[576] = new(576) { SkillchainA = "Reverberation", SkillchainB = "", SkillchainC = "" }, // Barracuda Dive
		[577] = new(577) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Water II
		[578] = new(578) { SkillchainA = "Detonation", SkillchainB = "", SkillchainC = "" }, // Tail Whip
		[581] = new(581) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Water IV
		[582] = new(582) { SkillchainA = "Distortion", SkillchainB = "Detonation", SkillchainC = "" }, // Spinning Dive
		[583] = new(583) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Grand Fall
		[584] = new(584) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Tidal Wave
		[586] = new(586) { Duration = 180, Status = 586 }, // Soothing Current
		[592] = new(592) { SkillchainA = "Detonation", SkillchainB = "", SkillchainC = "" }, // Claw
		[593] = new(593) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Aero II
		[595] = new(595) { Duration = 180, Status = 33 }, // Hastega
		[596] = new(596) { Duration = 900, Status = 36 }, // Aerial Armor
		[597] = new(597) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Aero IV
		[598] = new(598) { SkillchainA = "Fragmentation", SkillchainB = "Scission", SkillchainC = "" }, // Predator Claws
		[599] = new(599) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Wind Blade
		[600] = new(600) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Aerial Blast
		[601] = new(601) { Duration = 120, Status = 176 }, // Fleet Wind
		[602] = new(602) { Duration = 180, Status = 33 }, // Hastega II
		[608] = new(608) { SkillchainA = "Induration", SkillchainB = "", SkillchainC = "" }, // Axe Kick
		[609] = new(609) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Blizzard II
		[610] = new(610) { Duration = 180, Status = 35 }, // Frost Armor
		[612] = new(612) { SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Double Slap
		[613] = new(613) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Blizzard IV
		[614] = new(614) { SkillchainA = "Distortion", SkillchainB = "Scission", SkillchainC = "" }, // Rush
		[615] = new(615) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Heavenly Strike
		[616] = new(616) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Diamond Dust
		[618] = new(618) { Duration = 180, Status = 587 }, // Crystal Blessing
		[624] = new(624) { SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Shock Strike
		[626] = new(626) { Duration = 120, Status = 98 }, // Rolling Thunder
		[627] = new(627) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Thunderspark
		[628] = new(628) { Duration = 180, Status = 38 }, // Lightning Armor
		[629] = new(629) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Thunder IV
		[630] = new(630) { SkillchainA = "Fragmentation", SkillchainB = "Transfixion", SkillchainC = "" }, // Chaotic Strike
		[631] = new(631) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Thunderstorm
		[632] = new(632) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Judgment Bolt
		[634] = new(634) { SkillchainA = "Fragmentation", SkillchainB = "Scission", SkillchainC = "" }, // Volt Strike
		[656] = new(656) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Camisado
		[660] = new(660) { Duration = 180, Status = 116 }, // Noctoshield
		[661] = new(661) { Duration = 180, Status = 190 }, // Dream Shroud
		[662] = new(662) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Nether Blast
		[664] = new(664) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Ruinous Omen
		[665] = new(665) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Night Terror
		[667] = new(667) { SkillchainA = "Gravitation", SkillchainB = "Transfixion", SkillchainC = "" }, // Blindside
		[780] = new(780) { SkillchainA = "Distortion", SkillchainB = "Detonation", SkillchainC = "" }, // Regal Gash
		[960] = new(960) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Clarsach Call
		[961] = new(961) { SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Welt
		[962] = new(962) { Duration = 120, Status = 96 }, // Katabatic Blades
		[964] = new(964) { SkillchainA = "Detonation", SkillchainB = "", SkillchainC = "" }, // Roundhouse
		[965] = new(965) { Duration = 900, Status = 39 }, // Chinook
		[967] = new(967) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Sonic Buffet
		[968] = new(968) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Tornado II
		[969] = new(969) { Duration = 60, Status = 152 }, // Wind's Blessing
		[970] = new(970) { SkillchainA = "Fragmentation", SkillchainB = "Transfixion", SkillchainC = "" }, // Hysteric Assault
	};
}
