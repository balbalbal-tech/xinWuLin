
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000005c372a:
  5c372a:	55                   	push   rbp
  5c372b:	48 89 e5             	mov    rbp,rsp
  5c372e:	48 83 ec 60          	sub    rsp,0x60
  5c3732:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  5c3736:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  5c3739:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  5c373d:	48 89 4d b0          	mov    QWORD PTR [rbp-0x50],rcx
  5c3741:	44 89 45 ac          	mov    DWORD PTR [rbp-0x54],r8d
  5c3745:	c7 45 d8 00 00 00 00 	mov    DWORD PTR [rbp-0x28],0x0
  5c374c:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c374f:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5c3752:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  5c3755:	83 f8 01             	cmp    eax,0x1
  5c3758:	74 3f                	je     5c3799
  5c375a:	83 f8 02             	cmp    eax,0x2
  5c375d:	74 70                	je     5c37cf
  5c375f:	85 c0                	test   eax,eax
  5c3761:	75 7a                	jne    5c37dd
  5c3763:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5c3767:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c376d:	be 1f 00 00 00       	mov    esi,0x1f
  5c3772:	48 89 c7             	mov    rdi,rax
  5c3775:	e8 c0 10 f1 ff       	call   4d483a
  5c377a:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5c377d:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5c3781:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c3787:	be 1e 00 00 00       	mov    esi,0x1e
  5c378c:	48 89 c7             	mov    rdi,rax
  5c378f:	e8 a6 10 f1 ff       	call   4d483a
  5c3794:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5c3797:	eb 44                	jmp    5c37dd
  5c3799:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5c379d:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c37a3:	be 21 00 00 00       	mov    esi,0x21
  5c37a8:	48 89 c7             	mov    rdi,rax
  5c37ab:	e8 8a 10 f1 ff       	call   4d483a
  5c37b0:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  5c37b3:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5c37b7:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c37bd:	be 20 00 00 00       	mov    esi,0x20
  5c37c2:	48 89 c7             	mov    rdi,rax
  5c37c5:	e8 70 10 f1 ff       	call   4d483a
  5c37ca:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  5c37cd:	eb 0e                	jmp    5c37dd
  5c37cf:	c7 45 d8 01 00 00 00 	mov    DWORD PTR [rbp-0x28],0x1
  5c37d6:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  5c37dd:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c37e0:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  5c37e3:	8d 04 02             	lea    eax,[rdx+rax*1]
  5c37e6:	85 c0                	test   eax,eax
  5c37e8:	7f 19                	jg     5c3803
  5c37ea:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c37ee:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  5c37f4:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5c37f8:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  5c37fe:	e9 4f 02 00 00       	jmp    5c3a52
  5c3803:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  5c3806:	83 f8 01             	cmp    eax,0x1
  5c3809:	0f 84 ed 00 00 00    	je     5c38fc
  5c380f:	83 f8 01             	cmp    eax,0x1
  5c3812:	7f 09                	jg     5c381d
  5c3814:	85 c0                	test   eax,eax
  5c3816:	74 1c                	je     5c3834
  5c3818:	e9 13 01 00 00       	jmp    5c3930
  5c381d:	83 f8 02             	cmp    eax,0x2
  5c3820:	0f 84 e1 00 00 00    	je     5c3907
  5c3826:	83 f8 03             	cmp    eax,0x3
  5c3829:	0f 84 e3 00 00 00    	je     5c3912
  5c382f:	e9 fc 00 00 00       	jmp    5c3930
  5c3834:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  5c3837:	3b 45 dc             	cmp    eax,DWORD PTR [rbp-0x24]
  5c383a:	74 1b                	je     5c3857
  5c383c:	e8 a7 86 e8 ff       	call   44bee8
  5c3841:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  5c3844:	8b 4d d8             	mov    ecx,DWORD PTR [rbp-0x28]
  5c3847:	29 d1                	sub    ecx,edx
  5c3849:	89 c2                	mov    edx,eax
  5c384b:	c1 fa 1f             	sar    edx,0x1f
  5c384e:	f7 f9                	idiv   ecx
  5c3850:	89 d0                	mov    eax,edx
  5c3852:	03 45 dc             	add    eax,DWORD PTR [rbp-0x24]
  5c3855:	eb 03                	jmp    5c385a
  5c3857:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5c385a:	48 8b 55 b8          	mov    rdx,QWORD PTR [rbp-0x48]
  5c385e:	89 02                	mov    DWORD PTR [rdx],eax
  5c3860:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5c3864:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c386a:	be b6 00 00 00       	mov    esi,0xb6
  5c386f:	48 89 c7             	mov    rdi,rax
  5c3872:	e8 c3 0f f1 ff       	call   4d483a
  5c3877:	85 c0                	test   eax,eax
  5c3879:	75 22                	jne    5c389d
  5c387b:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5c387f:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c3885:	be db 00 00 00       	mov    esi,0xdb
  5c388a:	48 89 c7             	mov    rdi,rax
  5c388d:	e8 a8 0f f1 ff       	call   4d483a
  5c3892:	89 c7                	mov    edi,eax
  5c3894:	e8 67 11 f1 ff       	call   4d4a00
  5c3899:	85 c0                	test   eax,eax
  5c389b:	74 07                	je     5c38a4
  5c389d:	b8 01 00 00 00       	mov    eax,0x1
  5c38a2:	eb 05                	jmp    5c38a9
  5c38a4:	b8 00 00 00 00       	mov    eax,0x0
  5c38a9:	84 c0                	test   al,al
  5c38ab:	74 0b                	je     5c38b8
  5c38ad:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c38b1:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  5c38b4:	89 10                	mov    DWORD PTR [rax],edx
  5c38b6:	eb 78                	jmp    5c3930
  5c38b8:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5c38bc:	48 05 c0 01 00 00    	add    rax,0x1c0
  5c38c2:	be d8 00 00 00       	mov    esi,0xd8
  5c38c7:	48 89 c7             	mov    rdi,rax
  5c38ca:	e8 6b 0f f1 ff       	call   4d483a
  5c38cf:	89 c7                	mov    edi,eax
  5c38d1:	e8 2a 11 f1 ff       	call   4d4a00
  5c38d6:	85 c0                	test   eax,eax
  5c38d8:	0f 95 c0             	setne  al
  5c38db:	84 c0                	test   al,al
  5c38dd:	74 50                	je     5c392f
  5c38df:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5c38e2:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  5c38e5:	8d 04 02             	lea    eax,[rdx+rax*1]
  5c38e8:	89 c2                	mov    edx,eax
  5c38ea:	c1 ea 1f             	shr    edx,0x1f
  5c38ed:	8d 04 02             	lea    eax,[rdx+rax*1]
  5c38f0:	d1 f8                	sar    eax,1
  5c38f2:	89 c2                	mov    edx,eax
  5c38f4:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c38f8:	89 10                	mov    DWORD PTR [rax],edx
  5c38fa:	eb 34                	jmp    5c3930
  5c38fc:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c3900:	8b 55 dc             	mov    edx,DWORD PTR [rbp-0x24]
  5c3903:	89 10                	mov    DWORD PTR [rax],edx
  5c3905:	eb 29                	jmp    5c3930
  5c3907:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c390b:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  5c390e:	89 10                	mov    DWORD PTR [rax],edx
  5c3910:	eb 1e                	jmp    5c3930
  5c3912:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  5c3915:	8b 55 d8             	mov    edx,DWORD PTR [rbp-0x28]
  5c3918:	8d 04 02             	lea    eax,[rdx+rax*1]
  5c391b:	89 c2                	mov    edx,eax
  5c391d:	c1 ea 1f             	shr    edx,0x1f
  5c3920:	8d 04 02             	lea    eax,[rdx+rax*1]
  5c3923:	d1 f8                	sar    eax,1
  5c3925:	89 c2                	mov    edx,eax
  5c3927:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  5c392b:	89 10                	mov    DWORD PTR [rax],edx
  5c392d:	eb 01                	jmp    5c3930
  5c392f:	90                   	nop
  5c3930:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5c3934:	c7 00 00 00 00 00    	mov    DWORD PTR [rax],0x0
  5c393a:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  5c393e:	48 89 c7             	mov    rdi,rax
  5c3941:	e8 4e c2 03 00       	call   5ffb94
  5c3946:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5c394a:	48 83 7d e0 00       	cmp    QWORD PTR [rbp-0x20],0x0
  5c394f:	0f 84 fd 00 00 00    	je     5c3a52
  5c3955:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  5c3959:	48 05 a8 03 00 00    	add    rax,0x3a8
  5c395f:	be 02 00 00 00       	mov    esi,0x2
  5c3964:	48 89 c7             	mov    rdi,rax
  5c3967:	e8 10 60 1a 00       	call   76997c
  5c396c:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  5c396f:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  5c3973:	0f 8e d9 00 00 00    	jle    5c3a52
  5c3979:	48 8b 05 48 ab 8c 01 	mov    rax,QWORD PTR [rip+0x18cab48]        # 1e8e4c8
  5c3980:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  5c3987:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  5c398a:	89 d6                	mov    esi,edx
  5c398c:	48 89 c7             	mov    rdi,rax
  5c398f:	e8 ec 04 f3 ff       	call   4f3e80
  5c3994:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  5c3998:	48 83 7d f0 00       	cmp    QWORD PTR [rbp-0x10],0x0
  5c399d:	0f 84 af 00 00 00    	je     5c3a52
  5c39a3:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  5c39aa:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  5c39b1:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  5c39b5:	75 1e                	jne    5c39d5
  5c39b7:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5c39bb:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5c39be:	c1 f8 10             	sar    eax,0x10
  5c39c1:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5c39c4:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5c39c8:	8b 40 7c             	mov    eax,DWORD PTR [rax+0x7c]
  5c39cb:	25 ff ff 00 00       	and    eax,0xffff
  5c39d0:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  5c39d3:	eb 28                	jmp    5c39fd
  5c39d5:	83 7d c4 01          	cmp    DWORD PTR [rbp-0x3c],0x1
  5c39d9:	75 22                	jne    5c39fd
  5c39db:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5c39df:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5c39e5:	c1 f8 10             	sar    eax,0x10
  5c39e8:	89 45 f8             	mov    DWORD PTR [rbp-0x8],eax
  5c39eb:	48 8b 45 f0          	mov    rax,QWORD PTR [rbp-0x10]
  5c39ef:	8b 80 80 00 00 00    	mov    eax,DWORD PTR [rax+0x80]
  5c39f5:	25 ff ff 00 00       	and    eax,0xffff
  5c39fa:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  5c39fd:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  5c3a00:	3b 45 fc             	cmp    eax,DWORD PTR [rbp-0x4]
  5c3a03:	74 23                	je     5c3a28
  5c3a05:	e8 de 84 e8 ff       	call   44bee8
  5c3a0a:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  5c3a0d:	8b 4d f8             	mov    ecx,DWORD PTR [rbp-0x8]
  5c3a10:	29 d1                	sub    ecx,edx
  5c3a12:	89 c2                	mov    edx,eax
  5c3a14:	c1 fa 1f             	sar    edx,0x1f
  5c3a17:	f7 f9                	idiv   ecx
  5c3a19:	89 d0                	mov    eax,edx
  5c3a1b:	89 c2                	mov    edx,eax
  5c3a1d:	03 55 fc             	add    edx,DWORD PTR [rbp-0x4]
  5c3a20:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5c3a24:	89 10                	mov    DWORD PTR [rax],edx
  5c3a26:	eb 09                	jmp    5c3a31
  5c3a28:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5c3a2c:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  5c3a2f:	89 10                	mov    DWORD PTR [rax],edx
  5c3a31:	83 7d ac 03          	cmp    DWORD PTR [rbp-0x54],0x3
  5c3a35:	75 1b                	jne    5c3a52
  5c3a37:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  5c3a3a:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  5c3a3d:	8d 04 02             	lea    eax,[rdx+rax*1]
  5c3a40:	89 c2                	mov    edx,eax
  5c3a42:	c1 ea 1f             	shr    edx,0x1f
  5c3a45:	8d 04 02             	lea    eax,[rdx+rax*1]
  5c3a48:	d1 f8                	sar    eax,1
  5c3a4a:	89 c2                	mov    edx,eax
  5c3a4c:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  5c3a50:	89 10                	mov    DWORD PTR [rax],edx
  5c3a52:	c9                   	leave
  5c3a53:	c3                   	ret
