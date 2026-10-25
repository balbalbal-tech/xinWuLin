# npc-column47-call

hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005f79bc:
  5f79bc:	48 8d 85 e0 fc ff ff 	lea    rax,[rbp-0x320]
  5f79c3:	48 89 c7             	mov    rdi,rax
  5f79c6:	e8 7b 31 ec ff       	call   4bab46
  5f79cb:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  5f79ce:	48 83 c2 38          	add    rdx,0x38
  5f79d2:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  5f79d5:	48 8d 95 80 fc ff ff 	lea    rdx,[rbp-0x380]
  5f79dc:	8b 75 e0             	mov    esi,DWORD PTR [rbp-0x20]
  5f79df:	41 b9 40 00 00 00    	mov    r9d,0x40
  5f79e5:	49 89 d0             	mov    r8,rdx
  5f79e8:	48 8d 0d 29 20 da 00 	lea    rcx,[rip+0xda2029]        # 1399a18
  5f79ef:	ba 2f 00 00 00       	mov    edx,0x2f
  5f79f4:	48 89 c7             	mov    rdi,rax
  5f79f7:	ff d3                	call   rbx
  5f79f9:	0f b6 85 9a fa ff ff 	movzx  eax,BYTE PTR [rbp-0x566]
  5f7a00:	84 c0                	test   al,al
  5f7a02:	7e 29                	jle    5f7a2d
  5f7a04:	0f b6 85 80 fc ff ff 	movzx  eax,BYTE PTR [rbp-0x380]
  5f7a0b:	84 c0                	test   al,al
  5f7a0d:	74 1e                	je     5f7a2d
  5f7a0f:	8b 85 dc fc ff ff    	mov    eax,DWORD PTR [rbp-0x324]
  5f7a15:	48 8d 95 80 fc ff ff 	lea    rdx,[rbp-0x380]
  5f7a1c:	89 c6                	mov    esi,eax
  5f7a1e:	48 8b 05 ab 23 89 01 	mov    rax,QWORD PTR [rip+0x18923ab]        # 1e89dd0
  5f7a25:	48 89 c7             	mov    rdi,rax
  5f7a28:	e8 37 c9 33 00       	call   934364

# ini-open

hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000009343a6:
  9343a6:	48 8d 85 80 90 ff ff 	lea    rax,[rbp-0x6f80]
  9343ad:	48 89 c7             	mov    rdi,rax
  9343b0:	e8 1d 75 b2 ff       	call   45b8d2
  9343b5:	48 8b 85 78 58 ff ff 	mov    rax,QWORD PTR [rbp-0xa788]
  9343bc:	ba 00 00 00 00       	mov    edx,0x0
  9343c1:	be 00 00 00 00       	mov    esi,0x0
  9343c6:	48 89 c7             	mov    rdi,rax
  9343c9:	e8 5a 27 62 00       	call   f56b28
  9343ce:	48 89 c2             	mov    rdx,rax
  9343d1:	48 8d 85 80 90 ff ff 	lea    rax,[rbp-0x6f80]
  9343d8:	48 89 d6             	mov    rsi,rdx
  9343db:	48 89 c7             	mov    rdi,rax
  9343de:	e8 1f 75 b2 ff       	call   45b902
  9343e3:	48 8d 85 80 90 ff ff 	lea    rax,[rbp-0x6f80]
  9343ea:	48 89 c7             	mov    rdi,rax
  9343ed:	e8 40 75 b2 ff       	call   45b932
  9343f2:	83 f0 01             	xor    eax,0x1
  9343f5:	84 c0                	test   al,al
  9343f7:	0f 85 53 0b 00 00    	jne    934f50

# count-and-section

hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000009346a5:
  9346a5:	48 8d 85 80 90 ff ff 	lea    rax,[rbp-0x6f80]
  9346ac:	48 89 c7             	mov    rdi,rax
  9346af:	e8 96 72 b2 ff       	call   45b94a
  9346b4:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  9346b7:	48 83 c2 50          	add    rdx,0x50
  9346bb:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  9346be:	48 8d 95 7c 90 ff ff 	lea    rdx,[rbp-0x6f84]
  9346c5:	49 89 d0             	mov    r8,rdx
  9346c8:	b9 00 00 00 00       	mov    ecx,0x0
  9346cd:	48 8d 15 47 34 b1 00 	lea    rdx,[rip+0xb13447]        # 1447b1b
  9346d4:	48 8d 35 cf 33 b1 00 	lea    rsi,[rip+0xb133cf]        # 1447aaa
  9346db:	48 89 c7             	mov    rdi,rax
  9346de:	ff d3                	call   rbx
  9346e0:	8b 85 7c 90 ff ff    	mov    eax,DWORD PTR [rbp-0x6f84]
  9346e6:	83 f8 60             	cmp    eax,0x60
  9346e9:	7e 1b                	jle    934706
  9346eb:	48 8b 85 78 58 ff ff 	mov    rax,QWORD PTR [rbp-0xa788]
  9346f2:	48 89 c6             	mov    rsi,rax
  9346f5:	48 8d 3d 34 34 b1 00 	lea    rdi,[rip+0xb13434]        # 1447b30
  9346fc:	b8 00 00 00 00       	mov    eax,0x0
  934701:	e8 62 67 b1 ff       	call   44ae68
  934706:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  93470d:	e9 7e 07 00 00       	jmp    934e90
  934712:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  934715:	8d 50 01             	lea    edx,[rax+0x1]
  934718:	48 8d 85 30 90 ff ff 	lea    rax,[rbp-0x6fd0]
  93471f:	48 8d 35 34 34 b1 00 	lea    rsi,[rip+0xb13434]        # 1447b5a
  934726:	48 89 c7             	mov    rdi,rax
  934729:	b8 00 00 00 00       	mov    eax,0x0
  93472e:	e8 85 78 b1 ff       	call   44bfb8

# skill-pair-fields

hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000009348b3:
  9348b3:	48 8d 85 80 90 ff ff 	lea    rax,[rbp-0x6f80]
  9348ba:	48 89 c7             	mov    rdi,rax
  9348bd:	e8 88 70 b2 ff       	call   45b94a
  9348c2:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  9348c5:	48 83 c2 50          	add    rdx,0x50
  9348c9:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  9348cc:	48 8d 95 8c 90 ff ff 	lea    rdx,[rbp-0x6f74]
  9348d3:	48 8d b5 30 90 ff ff 	lea    rsi,[rbp-0x6fd0]
  9348da:	49 89 d0             	mov    r8,rdx
  9348dd:	b9 00 00 00 00       	mov    ecx,0x0
  9348e2:	48 8d 15 b6 32 b1 00 	lea    rdx,[rip+0xb132b6]        # 1447b9f
  9348e9:	48 89 c7             	mov    rdi,rax
  9348ec:	ff d3                	call   rbx
  9348ee:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  9348f1:	8b 95 8c 90 ff ff    	mov    edx,DWORD PTR [rbp-0x6f74]
  9348f7:	89 d1                	mov    ecx,edx
  9348f9:	48 63 d0             	movsxd rdx,eax
  9348fc:	48 89 d0             	mov    rax,rdx
  9348ff:	48 c1 e0 03          	shl    rax,0x3
  934903:	48 01 d0             	add    rax,rdx
  934906:	48 c1 e0 03          	shl    rax,0x3
  93490a:	48 01 d0             	add    rax,rdx
  93490d:	48 01 c0             	add    rax,rax
  934910:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  934914:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  934918:	48 2d 60 a6 00 00    	sub    rax,0xa660
  93491e:	66 89 48 0e          	mov    WORD PTR [rax+0xe],cx
  934922:	48 8d 85 80 90 ff ff 	lea    rax,[rbp-0x6f80]
  934929:	48 89 c7             	mov    rdi,rax
  93492c:	e8 19 70 b2 ff       	call   45b94a
  934931:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  934934:	48 83 c2 50          	add    rdx,0x50
  934938:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  93493b:	48 8d 95 8c 90 ff ff 	lea    rdx,[rbp-0x6f74]
  934942:	48 8d b5 30 90 ff ff 	lea    rsi,[rbp-0x6fd0]
  934949:	49 89 d0             	mov    r8,rdx
  93494c:	b9 00 00 00 00       	mov    ecx,0x0
  934951:	48 8d 15 4f 32 b1 00 	lea    rdx,[rip+0xb1324f]        # 1447ba7
  934958:	48 89 c7             	mov    rdi,rax
  93495b:	ff d3                	call   rbx
  93495d:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  934960:	8b 95 8c 90 ff ff    	mov    edx,DWORD PTR [rbp-0x6f74]
  934966:	89 d1                	mov    ecx,edx
  934968:	48 63 d0             	movsxd rdx,eax
  93496b:	48 89 d0             	mov    rax,rdx
  93496e:	48 c1 e0 03          	shl    rax,0x3
  934972:	48 01 d0             	add    rax,rdx
  934975:	48 c1 e0 03          	shl    rax,0x3
  934979:	48 01 d0             	add    rax,rdx
  93497c:	48 01 c0             	add    rax,rax
  93497f:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  934983:	48 8d 04 02          	lea    rax,[rdx+rax*1]
  934987:	48 2d 60 a6 00 00    	sub    rax,0xa660
  93498d:	66 89 48 10          	mov    WORD PTR [rax+0x10],cx

# count-loop-and-map

hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000934e8c:
  934e8c:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  934e90:	8b 85 7c 90 ff ff    	mov    eax,DWORD PTR [rbp-0x6f84]
  934e96:	39 45 ec             	cmp    DWORD PTR [rbp-0x14],eax
  934e99:	0f 9c c0             	setl   al
  934e9c:	84 c0                	test   al,al
  934e9e:	0f 85 6e f8 ff ff    	jne    934712
  934ea4:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  934ea7:	89 85 58 59 ff ff    	mov    DWORD PTR [rbp-0xa6a8],eax
  934ead:	48 8d 95 90 58 ff ff 	lea    rdx,[rbp-0xa770]
  934eb4:	48 8d 8d 84 58 ff ff 	lea    rcx,[rbp-0xa77c]
  934ebb:	48 8d 85 40 c8 ff ff 	lea    rax,[rbp-0x37c0]
  934ec2:	48 89 ce             	mov    rsi,rcx
  934ec5:	48 89 c7             	mov    rdi,rax
  934ec8:	e8 31 6b 00 00       	call   93b9fe
  934ecd:	48 8d 95 40 c8 ff ff 	lea    rdx,[rbp-0x37c0]
  934ed4:	48 8d 85 a0 90 ff ff 	lea    rax,[rbp-0x6f60]
  934edb:	48 89 d6             	mov    rsi,rdx
  934ede:	48 89 c7             	mov    rdi,rax
  934ee1:	e8 56 6b 00 00       	call   93ba3c
  934ee6:	48 8b 85 88 58 ff ff 	mov    rax,QWORD PTR [rbp-0xa778]
  934eed:	48 8d 95 a0 90 ff ff 	lea    rdx,[rbp-0x6f60]
  934ef4:	48 89 d6             	mov    rsi,rdx
  934ef7:	48 89 c7             	mov    rdi,rax
  934efa:	e8 85 6b 00 00       	call   93ba84

# pair-copies

hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000093b9fe:
  93b9fe:	55                   	push   rbp
  93b9ff:	48 89 e5             	mov    rbp,rsp
  93ba02:	48 83 ec 20          	sub    rsp,0x20
  93ba06:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  93ba0a:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  93ba0e:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  93ba12:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  93ba16:	8b 10                	mov    edx,DWORD PTR [rax]
  93ba18:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  93ba1c:	89 10                	mov    DWORD PTR [rax],edx
  93ba1e:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  93ba22:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  93ba26:	48 8d 4a 08          	lea    rcx,[rdx+0x8]
  93ba2a:	ba 98 37 00 00       	mov    edx,0x3798
  93ba2f:	48 89 c6             	mov    rsi,rax
  93ba32:	48 89 cf             	mov    rdi,rcx
  93ba35:	e8 8e 05 b1 ff       	call   44bfc8
  93ba3a:	c9                   	leave
  93ba3b:	c3                   	ret
  93ba3c:	55                   	push   rbp
  93ba3d:	48 89 e5             	mov    rbp,rsp
  93ba40:	53                   	push   rbx
  93ba41:	48 83 ec 18          	sub    rsp,0x18
  93ba45:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  93ba49:	48 89 75 e0          	mov    QWORD PTR [rbp-0x20],rsi
  93ba4d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  93ba51:	8b 10                	mov    edx,DWORD PTR [rax]
  93ba53:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  93ba57:	89 10                	mov    DWORD PTR [rax],edx
  93ba59:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  93ba5d:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  93ba61:	48 8d 4a 08          	lea    rcx,[rdx+0x8]
  93ba65:	48 8d 58 08          	lea    rbx,[rax+0x8]
  93ba69:	b8 98 37 00 00       	mov    eax,0x3798
  93ba6e:	48 89 c2             	mov    rdx,rax
  93ba71:	48 89 de             	mov    rsi,rbx
  93ba74:	48 89 cf             	mov    rdi,rcx
  93ba77:	e8 4c 05 b1 ff       	call   44bfc8
  93ba7c:	48 83 c4 18          	add    rsp,0x18
  93ba80:	5b                   	pop    rbx
  93ba81:	c9                   	leave
  93ba82:	c3                   	ret

# consumer-pair-outputs

hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

000000000093571c:
  93571c:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  935720:	48 89 c7             	mov    rdi,rax
  935723:	e8 1c 64 00 00       	call   93bb44
  935728:	48 89 c1             	mov    rcx,rax
  93572b:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  93572e:	48 63 d0             	movsxd rdx,eax
  935731:	48 89 d0             	mov    rax,rdx
  935734:	48 c1 e0 03          	shl    rax,0x3
  935738:	48 01 d0             	add    rax,rdx
  93573b:	48 c1 e0 03          	shl    rax,0x3
  93573f:	48 01 d0             	add    rax,rdx
  935742:	48 01 c0             	add    rax,rax
  935745:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  935749:	48 05 00 01 00 00    	add    rax,0x100
  93574f:	0f b7 40 16          	movzx  eax,WORD PTR [rax+0x16]
  935753:	0f b7 d0             	movzx  edx,ax
  935756:	48 8b 85 78 f7 ff ff 	mov    rax,QWORD PTR [rbp-0x888]
  93575d:	89 10                	mov    DWORD PTR [rax],edx
  93575f:	48 8d 45 b0          	lea    rax,[rbp-0x50]
  935763:	48 89 c7             	mov    rdi,rax
  935766:	e8 d9 63 00 00       	call   93bb44
  93576b:	48 89 c1             	mov    rcx,rax
  93576e:	8b 45 d0             	mov    eax,DWORD PTR [rbp-0x30]
  935771:	48 63 d0             	movsxd rdx,eax
  935774:	48 89 d0             	mov    rax,rdx
  935777:	48 c1 e0 03          	shl    rax,0x3
  93577b:	48 01 d0             	add    rax,rdx
  93577e:	48 c1 e0 03          	shl    rax,0x3
  935782:	48 01 d0             	add    rax,rdx
  935785:	48 01 c0             	add    rax,rax
  935788:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  93578c:	48 05 00 01 00 00    	add    rax,0x100
  935792:	0f b7 40 18          	movzx  eax,WORD PTR [rax+0x18]
  935796:	0f b7 d0             	movzx  edx,ax
  935799:	48 8b 45 10          	mov    rax,QWORD PTR [rbp+0x10]
  93579d:	89 10                	mov    DWORD PTR [rax],edx

# caller-output-args

hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000567501:
  567501:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  567508:	48 8d b8 6c 0f 00 00 	lea    rdi,[rax+0xf6c]
  56750f:	48 8b 85 60 ff ff ff 	mov    rax,QWORD PTR [rbp-0xa0]
  567516:	8b 88 40 18 00 00    	mov    ecx,DWORD PTR [rax+0x1840]
  56751c:	8b 45 e4             	mov    eax,DWORD PTR [rbp-0x1c]
  56751f:	48 8d 75 c0          	lea    rsi,[rbp-0x40]
  567523:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  567526:	48 8d 9d 70 ff ff ff 	lea    rbx,[rbp-0x90]
  56752d:	48 89 5c 24 08       	mov    QWORD PTR [rsp+0x8],rbx
  567532:	48 8d 5d bc          	lea    rbx,[rbp-0x44]
  567536:	48 89 1c 24          	mov    QWORD PTR [rsp],rbx
  56753a:	49 89 f1             	mov    r9,rsi
  56753d:	49 89 f8             	mov    r8,rdi
  567540:	89 c6                	mov    esi,eax
  567542:	48 8b 05 87 28 92 01 	mov    rax,QWORD PTR [rip+0x1922887]        # 1e89dd0
  567549:	48 89 c7             	mov    rdi,rax
  56754c:	e8 15 db 3c 00       	call   935066

# caller-skill-manager

hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005676f4:
  5676f4:	8b 55 bc             	mov    edx,DWORD PTR [rbp-0x44]
  5676f7:	8b 45 c0             	mov    eax,DWORD PTR [rbp-0x40]
  5676fa:	41 b8 ff ff ff ff    	mov    r8d,0xffffffff
  567700:	b9 00 00 00 00       	mov    ecx,0x0
  567705:	89 c6                	mov    esi,eax
  567707:	48 8b 05 12 62 92 01 	mov    rax,QWORD PTR [rip+0x1926212]        # 1e8d920
  56770e:	48 89 c7             	mov    rdi,rax
  567711:	e8 2a 8a 15 00       	call   6c0140
  567716:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  56771a:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  56771f:	0f 84 46 01 00 00    	je     56786b

# ini-getter

hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000f57e12:
  f57e12:	55                   	push   rbp
  f57e13:	48 89 e5             	mov    rbp,rsp
  f57e16:	53                   	push   rbx
  f57e17:	48 83 ec 58          	sub    rsp,0x58
  f57e1b:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  f57e1f:	48 89 75 c0          	mov    QWORD PTR [rbp-0x40],rsi
  f57e23:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  f57e27:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  f57e2a:	4c 89 45 a8          	mov    QWORD PTR [rbp-0x58],r8
  f57e2e:	48 8d 4d d0          	lea    rcx,[rbp-0x30]
  f57e32:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  f57e36:	48 8b 5d c0          	mov    rbx,QWORD PTR [rbp-0x40]
  f57e3a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  f57e3e:	41 b8 20 00 00 00    	mov    r8d,0x20
  f57e44:	48 89 de             	mov    rsi,rbx
  f57e47:	48 89 c7             	mov    rdi,rax
  f57e4a:	e8 c3 fd ff ff       	call   f57c12
  f57e4f:	85 c0                	test   eax,eax
  f57e51:	0f 95 c0             	setne  al
  f57e54:	84 c0                	test   al,al
  f57e56:	74 19                	je     f57e71
  f57e58:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  f57e5c:	48 89 c7             	mov    rdi,rax
  f57e5f:	e8 34 34 4f ff       	call   44b298
  f57e64:	48 8b 55 a8          	mov    rdx,QWORD PTR [rbp-0x58]
  f57e68:	89 02                	mov    DWORD PTR [rdx],eax
  f57e6a:	b8 01 00 00 00       	mov    eax,0x1
  f57e6f:	eb 0e                	jmp    f57e7f
  f57e71:	48 8b 45 a8          	mov    rax,QWORD PTR [rbp-0x58]
  f57e75:	8b 55 b4             	mov    edx,DWORD PTR [rbp-0x4c]
  f57e78:	89 10                	mov    DWORD PTR [rax],edx
  f57e7a:	b8 00 00 00 00       	mov    eax,0x0
  f57e7f:	48 83 c4 58          	add    rsp,0x58
  f57e83:	5b                   	pop    rbx
  f57e84:	c9                   	leave
  f57e85:	c3                   	ret
