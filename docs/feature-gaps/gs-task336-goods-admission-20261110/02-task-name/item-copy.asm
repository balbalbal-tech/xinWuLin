
fixed-hash-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000007842d4:
  7842d4:	55                   	push   rbp
  7842d5:	48 89 e5             	mov    rbp,rsp
  7842d8:	48 83 ec 10          	sub    rsp,0x10
  7842dc:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7842e0:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  7842e4:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  7842e8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7842ec:	48 89 d6             	mov    rsi,rdx
  7842ef:	48 89 c7             	mov    rdi,rax
  7842f2:	e8 55 fe ff ff       	call   78414c
  7842f7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7842fb:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  7842ff:	8b 52 70             	mov    edx,DWORD PTR [rdx+0x70]
  784302:	89 50 70             	mov    DWORD PTR [rax+0x70],edx
  784305:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784309:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  78430d:	0f b7 52 74          	movzx  edx,WORD PTR [rdx+0x74]
  784311:	66 89 50 74          	mov    WORD PTR [rax+0x74],dx
  784315:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784319:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  78431d:	8b 52 78             	mov    edx,DWORD PTR [rdx+0x78]
  784320:	89 50 78             	mov    DWORD PTR [rax+0x78],edx
  784323:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784327:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  78432b:	8b 52 7c             	mov    edx,DWORD PTR [rdx+0x7c]
  78432e:	89 50 7c             	mov    DWORD PTR [rax+0x7c],edx
  784331:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784335:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  784339:	8b 92 80 00 00 00    	mov    edx,DWORD PTR [rdx+0x80]
  78433f:	89 90 80 00 00 00    	mov    DWORD PTR [rax+0x80],edx
  784345:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784349:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  78434d:	8b 92 84 00 00 00    	mov    edx,DWORD PTR [rdx+0x84]
  784353:	89 90 84 00 00 00    	mov    DWORD PTR [rax+0x84],edx
  784359:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  78435d:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  784361:	0f b7 92 88 00 00 00 	movzx  edx,WORD PTR [rdx+0x88]
  784368:	66 89 90 88 00 00 00 	mov    WORD PTR [rax+0x88],dx
  78436f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784373:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  784377:	0f b7 92 8a 00 00 00 	movzx  edx,WORD PTR [rdx+0x8a]
  78437e:	66 89 90 8a 00 00 00 	mov    WORD PTR [rax+0x8a],dx
  784385:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784389:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  78438d:	0f b7 92 8c 00 00 00 	movzx  edx,WORD PTR [rdx+0x8c]
  784394:	66 89 90 8c 00 00 00 	mov    WORD PTR [rax+0x8c],dx
  78439b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  78439f:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  7843a3:	0f b7 92 8e 00 00 00 	movzx  edx,WORD PTR [rdx+0x8e]
  7843aa:	66 89 90 8e 00 00 00 	mov    WORD PTR [rax+0x8e],dx
  7843b1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7843b5:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  7843b9:	0f b7 92 90 00 00 00 	movzx  edx,WORD PTR [rdx+0x90]
  7843c0:	66 89 90 90 00 00 00 	mov    WORD PTR [rax+0x90],dx
  7843c7:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7843cb:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  7843cf:	0f b7 92 92 00 00 00 	movzx  edx,WORD PTR [rdx+0x92]
  7843d6:	66 89 90 92 00 00 00 	mov    WORD PTR [rax+0x92],dx
  7843dd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7843e1:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  7843e5:	0f b7 92 94 00 00 00 	movzx  edx,WORD PTR [rdx+0x94]
  7843ec:	66 89 90 94 00 00 00 	mov    WORD PTR [rax+0x94],dx
  7843f3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7843f7:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  7843fb:	0f b7 92 96 00 00 00 	movzx  edx,WORD PTR [rdx+0x96]
  784402:	66 89 90 96 00 00 00 	mov    WORD PTR [rax+0x96],dx
  784409:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  78440d:	0f b7 90 98 00 00 00 	movzx  edx,WORD PTR [rax+0x98]
  784414:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784418:	66 89 90 98 00 00 00 	mov    WORD PTR [rax+0x98],dx
  78441f:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  784423:	0f b7 90 9a 00 00 00 	movzx  edx,WORD PTR [rax+0x9a]
  78442a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  78442e:	66 89 90 9a 00 00 00 	mov    WORD PTR [rax+0x9a],dx
  784435:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784439:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  78443d:	0f b7 92 9c 00 00 00 	movzx  edx,WORD PTR [rdx+0x9c]
  784444:	66 89 90 9c 00 00 00 	mov    WORD PTR [rax+0x9c],dx
  78444b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  78444f:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  784453:	8b 92 a0 00 00 00    	mov    edx,DWORD PTR [rdx+0xa0]
  784459:	89 90 a0 00 00 00    	mov    DWORD PTR [rax+0xa0],edx
  78445f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784463:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  784467:	8b 92 a4 00 00 00    	mov    edx,DWORD PTR [rdx+0xa4]
  78446d:	89 90 a4 00 00 00    	mov    DWORD PTR [rax+0xa4],edx
  784473:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784477:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  78447b:	8b 92 a8 00 00 00    	mov    edx,DWORD PTR [rdx+0xa8]
  784481:	89 90 a8 00 00 00    	mov    DWORD PTR [rax+0xa8],edx
  784487:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  78448b:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  78448f:	8b 92 ac 00 00 00    	mov    edx,DWORD PTR [rdx+0xac]
  784495:	89 90 ac 00 00 00    	mov    DWORD PTR [rax+0xac],edx
  78449b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  78449f:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  7844a3:	8b 92 b0 00 00 00    	mov    edx,DWORD PTR [rdx+0xb0]
  7844a9:	89 90 b0 00 00 00    	mov    DWORD PTR [rax+0xb0],edx
  7844af:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7844b3:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  7844b7:	8b 92 b4 00 00 00    	mov    edx,DWORD PTR [rdx+0xb4]
  7844bd:	89 90 b4 00 00 00    	mov    DWORD PTR [rax+0xb4],edx
  7844c3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7844c7:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  7844cb:	8b 92 b8 00 00 00    	mov    edx,DWORD PTR [rdx+0xb8]
  7844d1:	89 90 b8 00 00 00    	mov    DWORD PTR [rax+0xb8],edx
  7844d7:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  7844db:	8b 90 bc 00 00 00    	mov    edx,DWORD PTR [rax+0xbc]
  7844e1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7844e5:	89 90 bc 00 00 00    	mov    DWORD PTR [rax+0xbc],edx
  7844eb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7844ef:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  7844f3:	48 8b 8a c0 00 00 00 	mov    rcx,QWORD PTR [rdx+0xc0]
  7844fa:	48 89 88 c0 00 00 00 	mov    QWORD PTR [rax+0xc0],rcx
  784501:	48 8b 8a c8 00 00 00 	mov    rcx,QWORD PTR [rdx+0xc8]
  784508:	48 89 88 c8 00 00 00 	mov    QWORD PTR [rax+0xc8],rcx
  78450f:	48 8b 8a d0 00 00 00 	mov    rcx,QWORD PTR [rdx+0xd0]
  784516:	48 89 88 d0 00 00 00 	mov    QWORD PTR [rax+0xd0],rcx
  78451d:	8b 92 d8 00 00 00    	mov    edx,DWORD PTR [rdx+0xd8]
  784523:	89 90 d8 00 00 00    	mov    DWORD PTR [rax+0xd8],edx
  784529:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  78452d:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  784531:	48 8b 8a dc 00 00 00 	mov    rcx,QWORD PTR [rdx+0xdc]
  784538:	48 89 88 dc 00 00 00 	mov    QWORD PTR [rax+0xdc],rcx
  78453f:	48 8b 8a e4 00 00 00 	mov    rcx,QWORD PTR [rdx+0xe4]
  784546:	48 89 88 e4 00 00 00 	mov    QWORD PTR [rax+0xe4],rcx
  78454d:	48 8b 8a ec 00 00 00 	mov    rcx,QWORD PTR [rdx+0xec]
  784554:	48 89 88 ec 00 00 00 	mov    QWORD PTR [rax+0xec],rcx
  78455b:	48 8b 8a f4 00 00 00 	mov    rcx,QWORD PTR [rdx+0xf4]
  784562:	48 89 88 f4 00 00 00 	mov    QWORD PTR [rax+0xf4],rcx
  784569:	48 8b 8a fc 00 00 00 	mov    rcx,QWORD PTR [rdx+0xfc]
  784570:	48 89 88 fc 00 00 00 	mov    QWORD PTR [rax+0xfc],rcx
  784577:	48 8b 8a 04 01 00 00 	mov    rcx,QWORD PTR [rdx+0x104]
  78457e:	48 89 88 04 01 00 00 	mov    QWORD PTR [rax+0x104],rcx
  784585:	48 8b 8a 0c 01 00 00 	mov    rcx,QWORD PTR [rdx+0x10c]
  78458c:	48 89 88 0c 01 00 00 	mov    QWORD PTR [rax+0x10c],rcx
  784593:	48 8b 8a 14 01 00 00 	mov    rcx,QWORD PTR [rdx+0x114]
  78459a:	48 89 88 14 01 00 00 	mov    QWORD PTR [rax+0x114],rcx
  7845a1:	48 8b 8a 1c 01 00 00 	mov    rcx,QWORD PTR [rdx+0x11c]
  7845a8:	48 89 88 1c 01 00 00 	mov    QWORD PTR [rax+0x11c],rcx
  7845af:	48 8b 8a 24 01 00 00 	mov    rcx,QWORD PTR [rdx+0x124]
  7845b6:	48 89 88 24 01 00 00 	mov    QWORD PTR [rax+0x124],rcx
  7845bd:	48 8b 8a 2c 01 00 00 	mov    rcx,QWORD PTR [rdx+0x12c]
  7845c4:	48 89 88 2c 01 00 00 	mov    QWORD PTR [rax+0x12c],rcx
  7845cb:	48 8b 8a 34 01 00 00 	mov    rcx,QWORD PTR [rdx+0x134]
  7845d2:	48 89 88 34 01 00 00 	mov    QWORD PTR [rax+0x134],rcx
  7845d9:	48 8b 8a 3c 01 00 00 	mov    rcx,QWORD PTR [rdx+0x13c]
  7845e0:	48 89 88 3c 01 00 00 	mov    QWORD PTR [rax+0x13c],rcx
  7845e7:	8b 92 44 01 00 00    	mov    edx,DWORD PTR [rdx+0x144]
  7845ed:	89 90 44 01 00 00    	mov    DWORD PTR [rax+0x144],edx
  7845f3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7845f7:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  7845fb:	48 8b 8a 48 01 00 00 	mov    rcx,QWORD PTR [rdx+0x148]
  784602:	48 89 88 48 01 00 00 	mov    QWORD PTR [rax+0x148],rcx
  784609:	48 8b 8a 50 01 00 00 	mov    rcx,QWORD PTR [rdx+0x150]
  784610:	48 89 88 50 01 00 00 	mov    QWORD PTR [rax+0x150],rcx
  784617:	48 8b 8a 58 01 00 00 	mov    rcx,QWORD PTR [rdx+0x158]
  78461e:	48 89 88 58 01 00 00 	mov    QWORD PTR [rax+0x158],rcx
  784625:	48 8b 8a 60 01 00 00 	mov    rcx,QWORD PTR [rdx+0x160]
  78462c:	48 89 88 60 01 00 00 	mov    QWORD PTR [rax+0x160],rcx
  784633:	48 8b 8a 68 01 00 00 	mov    rcx,QWORD PTR [rdx+0x168]
  78463a:	48 89 88 68 01 00 00 	mov    QWORD PTR [rax+0x168],rcx
  784641:	48 8b 8a 70 01 00 00 	mov    rcx,QWORD PTR [rdx+0x170]
  784648:	48 89 88 70 01 00 00 	mov    QWORD PTR [rax+0x170],rcx
  78464f:	48 8b 8a 78 01 00 00 	mov    rcx,QWORD PTR [rdx+0x178]
  784656:	48 89 88 78 01 00 00 	mov    QWORD PTR [rax+0x178],rcx
  78465d:	48 8b 8a 80 01 00 00 	mov    rcx,QWORD PTR [rdx+0x180]
  784664:	48 89 88 80 01 00 00 	mov    QWORD PTR [rax+0x180],rcx
  78466b:	48 8b 8a 88 01 00 00 	mov    rcx,QWORD PTR [rdx+0x188]
  784672:	48 89 88 88 01 00 00 	mov    QWORD PTR [rax+0x188],rcx
  784679:	48 8b 8a 90 01 00 00 	mov    rcx,QWORD PTR [rdx+0x190]
  784680:	48 89 88 90 01 00 00 	mov    QWORD PTR [rax+0x190],rcx
  784687:	48 8b 8a 98 01 00 00 	mov    rcx,QWORD PTR [rdx+0x198]
  78468e:	48 89 88 98 01 00 00 	mov    QWORD PTR [rax+0x198],rcx
  784695:	48 8b 8a a0 01 00 00 	mov    rcx,QWORD PTR [rdx+0x1a0]
  78469c:	48 89 88 a0 01 00 00 	mov    QWORD PTR [rax+0x1a0],rcx
  7846a3:	48 8b 8a a8 01 00 00 	mov    rcx,QWORD PTR [rdx+0x1a8]
  7846aa:	48 89 88 a8 01 00 00 	mov    QWORD PTR [rax+0x1a8],rcx
  7846b1:	8b 92 b0 01 00 00    	mov    edx,DWORD PTR [rdx+0x1b0]
  7846b7:	89 90 b0 01 00 00    	mov    DWORD PTR [rax+0x1b0],edx
  7846bd:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7846c1:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  7846c5:	48 8b 8a b4 01 00 00 	mov    rcx,QWORD PTR [rdx+0x1b4]
  7846cc:	48 89 88 b4 01 00 00 	mov    QWORD PTR [rax+0x1b4],rcx
  7846d3:	48 8b 8a bc 01 00 00 	mov    rcx,QWORD PTR [rdx+0x1bc]
  7846da:	48 89 88 bc 01 00 00 	mov    QWORD PTR [rax+0x1bc],rcx
  7846e1:	48 8b 8a c4 01 00 00 	mov    rcx,QWORD PTR [rdx+0x1c4]
  7846e8:	48 89 88 c4 01 00 00 	mov    QWORD PTR [rax+0x1c4],rcx
  7846ef:	48 8b 8a cc 01 00 00 	mov    rcx,QWORD PTR [rdx+0x1cc]
  7846f6:	48 89 88 cc 01 00 00 	mov    QWORD PTR [rax+0x1cc],rcx
  7846fd:	48 8b 8a d4 01 00 00 	mov    rcx,QWORD PTR [rdx+0x1d4]
  784704:	48 89 88 d4 01 00 00 	mov    QWORD PTR [rax+0x1d4],rcx
  78470b:	48 8b 8a dc 01 00 00 	mov    rcx,QWORD PTR [rdx+0x1dc]
  784712:	48 89 88 dc 01 00 00 	mov    QWORD PTR [rax+0x1dc],rcx
  784719:	48 8b 8a e4 01 00 00 	mov    rcx,QWORD PTR [rdx+0x1e4]
  784720:	48 89 88 e4 01 00 00 	mov    QWORD PTR [rax+0x1e4],rcx
  784727:	48 8b 8a ec 01 00 00 	mov    rcx,QWORD PTR [rdx+0x1ec]
  78472e:	48 89 88 ec 01 00 00 	mov    QWORD PTR [rax+0x1ec],rcx
  784735:	48 8b 92 f4 01 00 00 	mov    rdx,QWORD PTR [rdx+0x1f4]
  78473c:	48 89 90 f4 01 00 00 	mov    QWORD PTR [rax+0x1f4],rdx
  784743:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  784747:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  78474b:	48 81 c2 fc 01 00 00 	add    rdx,0x1fc
  784752:	48 05 fc 01 00 00    	add    rax,0x1fc
  784758:	8b 08                	mov    ecx,DWORD PTR [rax]
  78475a:	89 0a                	mov    DWORD PTR [rdx],ecx
  78475c:	48 83 c2 04          	add    rdx,0x4
  784760:	48 83 c0 04          	add    rax,0x4
  784764:	b9 59 00 00 00       	mov    ecx,0x59
  784769:	48 89 d7             	mov    rdi,rdx
  78476c:	48 89 c6             	mov    rsi,rax
  78476f:	f3 48 a5             	rep movs QWORD PTR es:[rdi],QWORD PTR ds:[rsi]
  784772:	48 89 f0             	mov    rax,rsi
  784775:	48 89 fa             	mov    rdx,rdi
  784778:	8b 08                	mov    ecx,DWORD PTR [rax]
  78477a:	89 0a                	mov    DWORD PTR [rdx],ecx
  78477c:	48 83 c2 04          	add    rdx,0x4
  784780:	48 83 c0 04          	add    rax,0x4
  784784:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  784788:	0f b7 90 cc 04 00 00 	movzx  edx,WORD PTR [rax+0x4cc]
  78478f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784793:	66 89 90 cc 04 00 00 	mov    WORD PTR [rax+0x4cc],dx
  78479a:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  78479e:	8b 90 d0 04 00 00    	mov    edx,DWORD PTR [rax+0x4d0]
  7847a4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7847a8:	89 90 d0 04 00 00    	mov    DWORD PTR [rax+0x4d0],edx
  7847ae:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  7847b2:	8b 90 d4 04 00 00    	mov    edx,DWORD PTR [rax+0x4d4]
  7847b8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7847bc:	89 90 d4 04 00 00    	mov    DWORD PTR [rax+0x4d4],edx
  7847c2:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  7847c6:	8b 90 d8 04 00 00    	mov    edx,DWORD PTR [rax+0x4d8]
  7847cc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7847d0:	89 90 d8 04 00 00    	mov    DWORD PTR [rax+0x4d8],edx
  7847d6:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  7847da:	8b 90 dc 04 00 00    	mov    edx,DWORD PTR [rax+0x4dc]
  7847e0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7847e4:	89 90 dc 04 00 00    	mov    DWORD PTR [rax+0x4dc],edx
  7847ea:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  7847ee:	0f b6 90 e0 04 00 00 	movzx  edx,BYTE PTR [rax+0x4e0]
  7847f5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7847f9:	88 90 e0 04 00 00    	mov    BYTE PTR [rax+0x4e0],dl
  7847ff:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  784803:	8b 90 e4 04 00 00    	mov    edx,DWORD PTR [rax+0x4e4]
  784809:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  78480d:	89 90 e4 04 00 00    	mov    DWORD PTR [rax+0x4e4],edx
  784813:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  784817:	0f b7 90 e8 04 00 00 	movzx  edx,WORD PTR [rax+0x4e8]
  78481e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784822:	66 89 90 e8 04 00 00 	mov    WORD PTR [rax+0x4e8],dx
  784829:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  78482d:	48 8d 90 f0 04 00 00 	lea    rdx,[rax+0x4f0]
  784834:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784838:	48 05 f0 04 00 00    	add    rax,0x4f0
  78483e:	48 89 d6             	mov    rsi,rdx
  784841:	48 89 c7             	mov    rdi,rax
  784844:	e8 83 f9 ff ff       	call   7841cc
  784849:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  78484d:	48 8d 90 18 05 00 00 	lea    rdx,[rax+0x518]
  784854:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784858:	48 05 18 05 00 00    	add    rax,0x518
  78485e:	48 89 d6             	mov    rsi,rdx
  784861:	48 89 c7             	mov    rdi,rax
  784864:	e8 b7 f9 ff ff       	call   784220
  784869:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  78486d:	48 8b 90 48 05 00 00 	mov    rdx,QWORD PTR [rax+0x548]
  784874:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784878:	48 89 90 48 05 00 00 	mov    QWORD PTR [rax+0x548],rdx
  78487f:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  784883:	8b 90 50 05 00 00    	mov    edx,DWORD PTR [rax+0x550]
  784889:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  78488d:	89 90 50 05 00 00    	mov    DWORD PTR [rax+0x550],edx
  784893:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784897:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  78489b:	8b 8a 54 05 00 00    	mov    ecx,DWORD PTR [rdx+0x554]
  7848a1:	89 88 54 05 00 00    	mov    DWORD PTR [rax+0x554],ecx
  7848a7:	0f b7 92 58 05 00 00 	movzx  edx,WORD PTR [rdx+0x558]
  7848ae:	66 89 90 58 05 00 00 	mov    WORD PTR [rax+0x558],dx
  7848b5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7848b9:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  7848bd:	8b 8a 5a 05 00 00    	mov    ecx,DWORD PTR [rdx+0x55a]
  7848c3:	89 88 5a 05 00 00    	mov    DWORD PTR [rax+0x55a],ecx
  7848c9:	0f b7 92 5e 05 00 00 	movzx  edx,WORD PTR [rdx+0x55e]
  7848d0:	66 89 90 5e 05 00 00 	mov    WORD PTR [rax+0x55e],dx
  7848d7:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  7848db:	8b 90 60 05 00 00    	mov    edx,DWORD PTR [rax+0x560]
  7848e1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7848e5:	89 90 60 05 00 00    	mov    DWORD PTR [rax+0x560],edx
  7848eb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7848ef:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  7848f3:	48 8b 8a 64 05 00 00 	mov    rcx,QWORD PTR [rdx+0x564]
  7848fa:	48 89 88 64 05 00 00 	mov    QWORD PTR [rax+0x564],rcx
  784901:	0f b7 92 6c 05 00 00 	movzx  edx,WORD PTR [rdx+0x56c]
  784908:	66 89 90 6c 05 00 00 	mov    WORD PTR [rax+0x56c],dx
  78490f:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  784913:	8b 90 70 05 00 00    	mov    edx,DWORD PTR [rax+0x570]
  784919:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  78491d:	89 90 70 05 00 00    	mov    DWORD PTR [rax+0x570],edx
  784923:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  784927:	8b 90 74 05 00 00    	mov    edx,DWORD PTR [rax+0x574]
  78492d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784931:	89 90 74 05 00 00    	mov    DWORD PTR [rax+0x574],edx
  784937:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  78493b:	8b 90 78 05 00 00    	mov    edx,DWORD PTR [rax+0x578]
  784941:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784945:	89 90 78 05 00 00    	mov    DWORD PTR [rax+0x578],edx
  78494b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  78494f:	8b 90 7c 05 00 00    	mov    edx,DWORD PTR [rax+0x57c]
  784955:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784959:	89 90 7c 05 00 00    	mov    DWORD PTR [rax+0x57c],edx
  78495f:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  784963:	0f b6 90 80 05 00 00 	movzx  edx,BYTE PTR [rax+0x580]
  78496a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  78496e:	88 90 80 05 00 00    	mov    BYTE PTR [rax+0x580],dl
  784974:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  784978:	0f b6 90 81 05 00 00 	movzx  edx,BYTE PTR [rax+0x581]
  78497f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784983:	88 90 81 05 00 00    	mov    BYTE PTR [rax+0x581],dl
  784989:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  78498d:	48 8b 90 88 05 00 00 	mov    rdx,QWORD PTR [rax+0x588]
  784994:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784998:	48 89 90 88 05 00 00 	mov    QWORD PTR [rax+0x588],rdx
  78499f:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  7849a3:	48 8b 90 90 05 00 00 	mov    rdx,QWORD PTR [rax+0x590]
  7849aa:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7849ae:	48 89 90 90 05 00 00 	mov    QWORD PTR [rax+0x590],rdx
  7849b5:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  7849b9:	48 8d 90 98 05 00 00 	lea    rdx,[rax+0x598]
  7849c0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7849c4:	48 05 98 05 00 00    	add    rax,0x598
  7849ca:	48 89 d6             	mov    rsi,rdx
  7849cd:	48 89 c7             	mov    rdi,rax
  7849d0:	e8 f7 f7 ff ff       	call   7841cc
  7849d5:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  7849d9:	48 8d 90 c0 05 00 00 	lea    rdx,[rax+0x5c0]
  7849e0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7849e4:	48 05 c0 05 00 00    	add    rax,0x5c0
  7849ea:	48 89 d6             	mov    rsi,rdx
  7849ed:	48 89 c7             	mov    rdi,rax
  7849f0:	e8 9b f8 ff ff       	call   784290
  7849f5:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  7849f9:	48 8b 90 f0 05 00 00 	mov    rdx,QWORD PTR [rax+0x5f0]
  784a00:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784a04:	48 89 90 f0 05 00 00 	mov    QWORD PTR [rax+0x5f0],rdx
  784a0b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784a0f:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  784a13:	48 8b 8a f8 05 00 00 	mov    rcx,QWORD PTR [rdx+0x5f8]
  784a1a:	48 89 88 f8 05 00 00 	mov    QWORD PTR [rax+0x5f8],rcx
  784a21:	48 8b 8a 00 06 00 00 	mov    rcx,QWORD PTR [rdx+0x600]
  784a28:	48 89 88 00 06 00 00 	mov    QWORD PTR [rax+0x600],rcx
  784a2f:	48 8b 92 08 06 00 00 	mov    rdx,QWORD PTR [rdx+0x608]
  784a36:	48 89 90 08 06 00 00 	mov    QWORD PTR [rax+0x608],rdx
  784a3d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784a41:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  784a45:	48 8b 8a 10 06 00 00 	mov    rcx,QWORD PTR [rdx+0x610]
  784a4c:	48 89 88 10 06 00 00 	mov    QWORD PTR [rax+0x610],rcx
  784a53:	48 8b 8a 18 06 00 00 	mov    rcx,QWORD PTR [rdx+0x618]
  784a5a:	48 89 88 18 06 00 00 	mov    QWORD PTR [rax+0x618],rcx
  784a61:	8b 92 20 06 00 00    	mov    edx,DWORD PTR [rdx+0x620]
  784a67:	89 90 20 06 00 00    	mov    DWORD PTR [rax+0x620],edx
  784a6d:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  784a71:	8b 90 24 06 00 00    	mov    edx,DWORD PTR [rax+0x624]
  784a77:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784a7b:	89 90 24 06 00 00    	mov    DWORD PTR [rax+0x624],edx
  784a81:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  784a85:	8b 90 28 06 00 00    	mov    edx,DWORD PTR [rax+0x628]
  784a8b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784a8f:	89 90 28 06 00 00    	mov    DWORD PTR [rax+0x628],edx
  784a95:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  784a99:	0f b6 90 2c 06 00 00 	movzx  edx,BYTE PTR [rax+0x62c]
  784aa0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784aa4:	88 90 2c 06 00 00    	mov    BYTE PTR [rax+0x62c],dl
  784aaa:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  784aae:	0f b6 90 2d 06 00 00 	movzx  edx,BYTE PTR [rax+0x62d]
  784ab5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784ab9:	88 90 2d 06 00 00    	mov    BYTE PTR [rax+0x62d],dl
  784abf:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  784ac3:	0f b7 90 2e 06 00 00 	movzx  edx,WORD PTR [rax+0x62e]
  784aca:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784ace:	66 89 90 2e 06 00 00 	mov    WORD PTR [rax+0x62e],dx
  784ad5:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  784ad9:	8b 90 30 06 00 00    	mov    edx,DWORD PTR [rax+0x630]
  784adf:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784ae3:	89 90 30 06 00 00    	mov    DWORD PTR [rax+0x630],edx
  784ae9:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  784aed:	8b 90 34 06 00 00    	mov    edx,DWORD PTR [rax+0x634]
  784af3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784af7:	89 90 34 06 00 00    	mov    DWORD PTR [rax+0x634],edx
  784afd:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  784b01:	8b 90 38 06 00 00    	mov    edx,DWORD PTR [rax+0x638]
  784b07:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784b0b:	89 90 38 06 00 00    	mov    DWORD PTR [rax+0x638],edx
  784b11:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784b15:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  784b19:	8b 8a 3c 06 00 00    	mov    ecx,DWORD PTR [rdx+0x63c]
  784b1f:	89 88 3c 06 00 00    	mov    DWORD PTR [rax+0x63c],ecx
  784b25:	0f b7 92 40 06 00 00 	movzx  edx,WORD PTR [rdx+0x640]
  784b2c:	66 89 90 40 06 00 00 	mov    WORD PTR [rax+0x640],dx
  784b33:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784b37:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  784b3b:	48 8b 8a 42 06 00 00 	mov    rcx,QWORD PTR [rdx+0x642]
  784b42:	48 89 88 42 06 00 00 	mov    QWORD PTR [rax+0x642],rcx
  784b49:	48 8b 92 4a 06 00 00 	mov    rdx,QWORD PTR [rdx+0x64a]
  784b50:	48 89 90 4a 06 00 00 	mov    QWORD PTR [rax+0x64a],rdx
  784b57:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  784b5b:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  784b5f:	48 81 c2 54 06 00 00 	add    rdx,0x654
  784b66:	48 05 54 06 00 00    	add    rax,0x654
  784b6c:	8b 08                	mov    ecx,DWORD PTR [rax]
  784b6e:	89 0a                	mov    DWORD PTR [rdx],ecx
  784b70:	48 83 c2 04          	add    rdx,0x4
  784b74:	48 83 c0 04          	add    rax,0x4
  784b78:	b9 11 00 00 00       	mov    ecx,0x11
  784b7d:	48 89 d7             	mov    rdi,rdx
  784b80:	48 89 c6             	mov    rsi,rax
  784b83:	f3 48 a5             	rep movs QWORD PTR es:[rdi],QWORD PTR ds:[rsi]
  784b86:	48 89 f0             	mov    rax,rsi
  784b89:	48 89 fa             	mov    rdx,rdi
  784b8c:	8b 08                	mov    ecx,DWORD PTR [rax]
  784b8e:	89 0a                	mov    DWORD PTR [rdx],ecx
  784b90:	48 83 c2 04          	add    rdx,0x4
  784b94:	48 83 c0 04          	add    rax,0x4
  784b98:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  784b9c:	c9                   	leave
  784b9d:	c3                   	ret
