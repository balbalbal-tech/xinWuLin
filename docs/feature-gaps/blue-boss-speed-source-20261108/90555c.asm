  90555c:	55                   	push   rbp
  90555d:	48 89 e5             	mov    rbp,rsp
  905560:	41 54                	push   r12
  905562:	53                   	push   rbx
  905563:	48 81 ec 40 01 00 00 	sub    rsp,0x140
  90556a:	48 89 bd c8 fe ff ff 	mov    QWORD PTR [rbp-0x138],rdi
  905571:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  905575:	48 89 c7             	mov    rdi,rax
  905578:	e8 81 55 bb ff       	call   4baafe
  90557d:	ba 00 00 00 00       	mov    edx,0x0
  905582:	be 00 00 00 00       	mov    esi,0x0
  905587:	48 8d 3d 12 79 b3 00 	lea    rdi,[rip+0xb37912]        # 143cea0
  90558e:	e8 41 4b 65 00       	call   f5a0d4
  905593:	48 89 c2             	mov    rdx,rax
  905596:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  90559a:	48 89 d6             	mov    rsi,rdx
  90559d:	48 89 c7             	mov    rdi,rax
  9055a0:	e8 29 55 bb ff       	call   4baace
  9055a5:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  9055a9:	48 89 c7             	mov    rdi,rax
  9055ac:	e8 7d 55 bb ff       	call   4bab2e
  9055b1:	83 f0 01             	xor    eax,0x1
  9055b4:	84 c0                	test   al,al
  9055b6:	74 1d                	je     9055d5
  9055b8:	48 8d 35 e1 78 b3 00 	lea    rsi,[rip+0xb378e1]        # 143cea0
  9055bf:	48 8d 3d ff 78 b3 00 	lea    rdi,[rip+0xb378ff]        # 143cec5
  9055c6:	b8 00 00 00 00       	mov    eax,0x0
  9055cb:	e8 98 58 b4 ff       	call   44ae68
  9055d0:	e9 5c 08 00 00       	jmp    905e31
  9055d5:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  9055d9:	48 89 c7             	mov    rdi,rax
  9055dc:	e8 65 55 bb ff       	call   4bab46
  9055e1:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  9055e4:	48 83 c2 28          	add    rdx,0x28
  9055e8:	48 8b 12             	mov    rdx,QWORD PTR [rdx]
  9055eb:	48 89 c7             	mov    rdi,rax
  9055ee:	ff d2                	call   rdx
  9055f0:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  9055f3:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  9055f6:	89 c2                	mov    edx,eax
  9055f8:	48 8b 85 c8 fe ff ff 	mov    rax,QWORD PTR [rbp-0x138]
  9055ff:	66 89 90 08 18 00 00 	mov    WORD PTR [rax+0x1808],dx
  905606:	c7 45 ec 02 00 00 00 	mov    DWORD PTR [rbp-0x14],0x2
  90560d:	e9 ed 07 00 00       	jmp    905dff
  905612:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  905616:	48 89 c7             	mov    rdi,rax
  905619:	e8 28 55 bb ff       	call   4bab46
  90561e:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  905621:	48 83 c2 48          	add    rdx,0x48
  905625:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  905628:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  90562c:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  90562f:	41 b9 01 00 00 00    	mov    r9d,0x1
  905635:	49 89 d0             	mov    r8,rdx
  905638:	b9 00 00 00 00       	mov    ecx,0x0
  90563d:	48 8d 15 89 78 b3 00 	lea    rdx,[rip+0xb37889]        # 143cecd
  905644:	48 89 c7             	mov    rdi,rax
  905647:	ff d3                	call   rbx
  905649:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  90564c:	8d 50 fe             	lea    edx,[rax-0x2]
  90564f:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  905652:	89 c3                	mov    ebx,eax
  905654:	48 8b 8d c8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x138]
  90565b:	48 63 d2             	movsxd rdx,edx
  90565e:	48 89 d0             	mov    rax,rdx
  905661:	48 01 c0             	add    rax,rax
  905664:	48 01 d0             	add    rax,rdx
  905667:	48 c1 e0 04          	shl    rax,0x4
  90566b:	66 89 5c 08 08       	mov    WORD PTR [rax+rcx*1+0x8],bx
  905670:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  905674:	48 89 c7             	mov    rdi,rax
  905677:	e8 ca 54 bb ff       	call   4bab46
  90567c:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  90567f:	48 83 c2 48          	add    rdx,0x48
  905683:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  905686:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  90568a:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  90568d:	41 b9 01 00 00 00    	mov    r9d,0x1
  905693:	49 89 d0             	mov    r8,rdx
  905696:	b9 00 00 00 00       	mov    ecx,0x0
  90569b:	48 8d 15 31 78 b3 00 	lea    rdx,[rip+0xb37831]        # 143ced3
  9056a2:	48 89 c7             	mov    rdi,rax
  9056a5:	ff d3                	call   rbx
  9056a7:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  9056aa:	8d 50 fe             	lea    edx,[rax-0x2]
  9056ad:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  9056b0:	89 c3                	mov    ebx,eax
  9056b2:	48 8b 8d c8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x138]
  9056b9:	48 63 d2             	movsxd rdx,edx
  9056bc:	48 89 d0             	mov    rax,rdx
  9056bf:	48 01 c0             	add    rax,rax
  9056c2:	48 01 d0             	add    rax,rdx
  9056c5:	48 c1 e0 03          	shl    rax,0x3
  9056c9:	48 83 c0 01          	add    rax,0x1
  9056cd:	66 89 5c 41 08       	mov    WORD PTR [rcx+rax*2+0x8],bx
  9056d2:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  9056d6:	48 89 c7             	mov    rdi,rax
  9056d9:	e8 68 54 bb ff       	call   4bab46
  9056de:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  9056e1:	48 83 c2 48          	add    rdx,0x48
  9056e5:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  9056e8:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  9056ec:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  9056ef:	41 b9 01 00 00 00    	mov    r9d,0x1
  9056f5:	49 89 d0             	mov    r8,rdx
  9056f8:	b9 00 00 00 00       	mov    ecx,0x0
  9056fd:	48 8d 15 d4 77 b3 00 	lea    rdx,[rip+0xb377d4]        # 143ced8
  905704:	48 89 c7             	mov    rdi,rax
  905707:	ff d3                	call   rbx
  905709:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  90570c:	8d 50 fe             	lea    edx,[rax-0x2]
  90570f:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  905712:	89 c3                	mov    ebx,eax
  905714:	48 8b 8d c8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x138]
  90571b:	48 63 d2             	movsxd rdx,edx
  90571e:	48 89 d0             	mov    rax,rdx
  905721:	48 01 c0             	add    rax,rax
  905724:	48 01 d0             	add    rax,rdx
  905727:	48 c1 e0 02          	shl    rax,0x2
  90572b:	48 83 c0 01          	add    rax,0x1
  90572f:	66 89 5c 81 08       	mov    WORD PTR [rcx+rax*4+0x8],bx
  905734:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  905738:	48 89 c7             	mov    rdi,rax
  90573b:	e8 06 54 bb ff       	call   4bab46
  905740:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  905743:	48 83 c2 48          	add    rdx,0x48
  905747:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  90574a:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  90574e:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  905751:	41 b9 01 00 00 00    	mov    r9d,0x1
  905757:	49 89 d0             	mov    r8,rdx
  90575a:	b9 00 00 00 00       	mov    ecx,0x0
  90575f:	48 8d 15 76 77 b3 00 	lea    rdx,[rip+0xb37776]        # 143cedc
  905766:	48 89 c7             	mov    rdi,rax
  905769:	ff d3                	call   rbx
  90576b:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  90576e:	8d 50 fe             	lea    edx,[rax-0x2]
  905771:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  905774:	89 c1                	mov    ecx,eax
  905776:	48 8b 9d c8 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x138]
  90577d:	48 63 d2             	movsxd rdx,edx
  905780:	48 89 d0             	mov    rax,rdx
  905783:	48 01 c0             	add    rax,rax
  905786:	48 01 d0             	add    rax,rdx
  905789:	48 c1 e0 04          	shl    rax,0x4
  90578d:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  905791:	48 83 c0 06          	add    rax,0x6
  905795:	66 89 48 08          	mov    WORD PTR [rax+0x8],cx
  905799:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  90579d:	48 89 c7             	mov    rdi,rax
  9057a0:	e8 a1 53 bb ff       	call   4bab46
  9057a5:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  9057a8:	48 83 c2 48          	add    rdx,0x48
  9057ac:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  9057af:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  9057b3:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  9057b6:	41 b9 01 00 00 00    	mov    r9d,0x1
  9057bc:	49 89 d0             	mov    r8,rdx
  9057bf:	b9 00 00 00 00       	mov    ecx,0x0
  9057c4:	48 8d 15 14 77 b3 00 	lea    rdx,[rip+0xb37714]        # 143cedf
  9057cb:	48 89 c7             	mov    rdi,rax
  9057ce:	ff d3                	call   rbx
  9057d0:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  9057d3:	8d 50 fe             	lea    edx,[rax-0x2]
  9057d6:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  9057d9:	89 c3                	mov    ebx,eax
  9057db:	48 8b 8d c8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x138]
  9057e2:	48 63 d2             	movsxd rdx,edx
  9057e5:	48 89 d0             	mov    rax,rdx
  9057e8:	48 01 c0             	add    rax,rax
  9057eb:	48 01 d0             	add    rax,rdx
  9057ee:	48 01 c0             	add    rax,rax
  9057f1:	48 83 c0 01          	add    rax,0x1
  9057f5:	66 89 5c c1 08       	mov    WORD PTR [rcx+rax*8+0x8],bx
  9057fa:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  9057fe:	48 89 c7             	mov    rdi,rax
  905801:	e8 40 53 bb ff       	call   4bab46
  905806:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  905809:	48 83 c2 48          	add    rdx,0x48
  90580d:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  905810:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  905814:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  905817:	41 b9 01 00 00 00    	mov    r9d,0x1
  90581d:	49 89 d0             	mov    r8,rdx
  905820:	b9 00 00 00 00       	mov    ecx,0x0
  905825:	48 8d 15 bf 76 b3 00 	lea    rdx,[rip+0xb376bf]        # 143ceeb
  90582c:	48 89 c7             	mov    rdi,rax
  90582f:	ff d3                	call   rbx
  905831:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  905834:	8d 50 fe             	lea    edx,[rax-0x2]
  905837:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  90583a:	89 c1                	mov    ecx,eax
  90583c:	48 8b 9d c8 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x138]
  905843:	48 63 d2             	movsxd rdx,edx
  905846:	48 89 d0             	mov    rax,rdx
  905849:	48 01 c0             	add    rax,rax
  90584c:	48 01 d0             	add    rax,rdx
  90584f:	48 c1 e0 04          	shl    rax,0x4
  905853:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  905857:	48 83 c0 0a          	add    rax,0xa
  90585b:	66 89 48 08          	mov    WORD PTR [rax+0x8],cx
  90585f:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  905863:	48 89 c7             	mov    rdi,rax
  905866:	e8 db 52 bb ff       	call   4bab46
  90586b:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  90586e:	48 83 c2 48          	add    rdx,0x48
  905872:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  905875:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  905879:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  90587c:	41 b9 01 00 00 00    	mov    r9d,0x1
  905882:	49 89 d0             	mov    r8,rdx
  905885:	b9 00 00 00 00       	mov    ecx,0x0
  90588a:	48 8d 15 64 76 b3 00 	lea    rdx,[rip+0xb37664]        # 143cef5
  905891:	48 89 c7             	mov    rdi,rax
  905894:	ff d3                	call   rbx
  905896:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  905899:	8d 50 fe             	lea    edx,[rax-0x2]
  90589c:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  90589f:	89 c1                	mov    ecx,eax
  9058a1:	48 8b 9d c8 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x138]
  9058a8:	48 63 d2             	movsxd rdx,edx
  9058ab:	48 89 d0             	mov    rax,rdx
  9058ae:	48 01 c0             	add    rax,rax
  9058b1:	48 01 d0             	add    rax,rdx
  9058b4:	48 c1 e0 04          	shl    rax,0x4
  9058b8:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  9058bc:	48 83 c0 0c          	add    rax,0xc
  9058c0:	66 89 48 08          	mov    WORD PTR [rax+0x8],cx
  9058c4:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  9058c8:	48 89 c7             	mov    rdi,rax
  9058cb:	e8 76 52 bb ff       	call   4bab46
  9058d0:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  9058d3:	48 83 c2 48          	add    rdx,0x48
  9058d7:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  9058da:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  9058de:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  9058e1:	41 b9 01 00 00 00    	mov    r9d,0x1
  9058e7:	49 89 d0             	mov    r8,rdx
  9058ea:	b9 00 00 00 00       	mov    ecx,0x0
  9058ef:	48 8d 15 0e 76 b3 00 	lea    rdx,[rip+0xb3760e]        # 143cf04
  9058f6:	48 89 c7             	mov    rdi,rax
  9058f9:	ff d3                	call   rbx
  9058fb:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  9058fe:	8d 50 fe             	lea    edx,[rax-0x2]
  905901:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  905904:	89 c1                	mov    ecx,eax
  905906:	48 8b 9d c8 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x138]
  90590d:	48 63 d2             	movsxd rdx,edx
  905910:	48 89 d0             	mov    rax,rdx
  905913:	48 01 c0             	add    rax,rax
  905916:	48 01 d0             	add    rax,rdx
  905919:	48 c1 e0 04          	shl    rax,0x4
  90591d:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  905921:	48 83 c0 0e          	add    rax,0xe
  905925:	66 89 48 08          	mov    WORD PTR [rax+0x8],cx
  905929:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  90592d:	48 89 c7             	mov    rdi,rax
  905930:	e8 11 52 bb ff       	call   4bab46
  905935:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  905938:	48 83 c2 48          	add    rdx,0x48
  90593c:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  90593f:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  905943:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  905946:	41 b9 01 00 00 00    	mov    r9d,0x1
  90594c:	49 89 d0             	mov    r8,rdx
  90594f:	b9 00 00 00 00       	mov    ecx,0x0
  905954:	48 8d 15 b5 75 b3 00 	lea    rdx,[rip+0xb375b5]        # 143cf10
  90595b:	48 89 c7             	mov    rdi,rax
  90595e:	ff d3                	call   rbx
  905960:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  905963:	8d 50 fe             	lea    edx,[rax-0x2]
  905966:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  905969:	89 c3                	mov    ebx,eax
  90596b:	48 8b 8d c8 fe ff ff 	mov    rcx,QWORD PTR [rbp-0x138]
  905972:	48 63 d2             	movsxd rdx,edx
  905975:	48 89 d0             	mov    rax,rdx
  905978:	48 01 c0             	add    rax,rax
  90597b:	48 01 d0             	add    rax,rdx
  90597e:	48 83 c0 01          	add    rax,0x1
  905982:	48 c1 e0 04          	shl    rax,0x4
  905986:	66 89 5c 08 08       	mov    WORD PTR [rax+rcx*1+0x8],bx
  90598b:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  90598f:	48 89 c7             	mov    rdi,rax
  905992:	e8 af 51 bb ff       	call   4bab46
  905997:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  90599a:	48 83 c2 48          	add    rdx,0x48
  90599e:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  9059a1:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  9059a5:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  9059a8:	41 b9 01 00 00 00    	mov    r9d,0x1
  9059ae:	49 89 d0             	mov    r8,rdx
  9059b1:	b9 00 00 00 00       	mov    ecx,0x0
  9059b6:	48 8d 15 63 75 b3 00 	lea    rdx,[rip+0xb37563]        # 143cf20
  9059bd:	48 89 c7             	mov    rdi,rax
  9059c0:	ff d3                	call   rbx
  9059c2:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  9059c5:	8d 50 fe             	lea    edx,[rax-0x2]
  9059c8:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  9059cb:	89 c1                	mov    ecx,eax
  9059cd:	48 8b 9d c8 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x138]
  9059d4:	48 63 d2             	movsxd rdx,edx
  9059d7:	48 89 d0             	mov    rax,rdx
  9059da:	48 01 c0             	add    rax,rax
  9059dd:	48 01 d0             	add    rax,rdx
  9059e0:	48 c1 e0 04          	shl    rax,0x4
  9059e4:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  9059e8:	48 83 c0 12          	add    rax,0x12
  9059ec:	66 89 48 08          	mov    WORD PTR [rax+0x8],cx
  9059f0:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  9059f4:	48 89 c7             	mov    rdi,rax
  9059f7:	e8 4a 51 bb ff       	call   4bab46
  9059fc:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  9059ff:	48 83 c2 48          	add    rdx,0x48
  905a03:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  905a06:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  905a0a:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  905a0d:	41 b9 01 00 00 00    	mov    r9d,0x1
  905a13:	49 89 d0             	mov    r8,rdx
  905a16:	b9 00 00 00 00       	mov    ecx,0x0
  905a1b:	48 8d 15 0b 75 b3 00 	lea    rdx,[rip+0xb3750b]        # 143cf2d
  905a22:	48 89 c7             	mov    rdi,rax
  905a25:	ff d3                	call   rbx
  905a27:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  905a2a:	8d 50 fe             	lea    edx,[rax-0x2]
  905a2d:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  905a30:	89 c1                	mov    ecx,eax
  905a32:	48 8b 9d c8 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x138]
  905a39:	48 63 d2             	movsxd rdx,edx
  905a3c:	48 89 d0             	mov    rax,rdx
  905a3f:	48 01 c0             	add    rax,rax
  905a42:	48 01 d0             	add    rax,rdx
  905a45:	48 c1 e0 04          	shl    rax,0x4
  905a49:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  905a4d:	48 83 c0 14          	add    rax,0x14
  905a51:	66 89 48 08          	mov    WORD PTR [rax+0x8],cx
  905a55:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  905a59:	48 89 c7             	mov    rdi,rax
  905a5c:	e8 e5 50 bb ff       	call   4bab46
  905a61:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  905a64:	48 83 c2 48          	add    rdx,0x48
  905a68:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  905a6b:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  905a6f:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  905a72:	41 b9 01 00 00 00    	mov    r9d,0x1
  905a78:	49 89 d0             	mov    r8,rdx
  905a7b:	b9 00 00 00 00       	mov    ecx,0x0
  905a80:	48 8d 15 b4 74 b3 00 	lea    rdx,[rip+0xb374b4]        # 143cf3b
  905a87:	48 89 c7             	mov    rdi,rax
  905a8a:	ff d3                	call   rbx
  905a8c:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  905a8f:	8d 50 fe             	lea    edx,[rax-0x2]
  905a92:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  905a95:	89 c1                	mov    ecx,eax
  905a97:	48 8b 9d c8 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x138]
  905a9e:	48 63 d2             	movsxd rdx,edx
  905aa1:	48 89 d0             	mov    rax,rdx
  905aa4:	48 01 c0             	add    rax,rax
  905aa7:	48 01 d0             	add    rax,rdx
  905aaa:	48 c1 e0 04          	shl    rax,0x4
  905aae:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  905ab2:	48 83 c0 16          	add    rax,0x16
  905ab6:	66 89 48 08          	mov    WORD PTR [rax+0x8],cx
  905aba:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  905abe:	48 89 c7             	mov    rdi,rax
  905ac1:	e8 80 50 bb ff       	call   4bab46
  905ac6:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  905ac9:	48 83 c2 48          	add    rdx,0x48
  905acd:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  905ad0:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  905ad4:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  905ad7:	41 b9 01 00 00 00    	mov    r9d,0x1
  905add:	49 89 d0             	mov    r8,rdx
  905ae0:	b9 00 00 00 00       	mov    ecx,0x0
  905ae5:	48 8d 15 5b 74 b3 00 	lea    rdx,[rip+0xb3745b]        # 143cf47
  905aec:	48 89 c7             	mov    rdi,rax
  905aef:	ff d3                	call   rbx
  905af1:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  905af4:	8d 50 fe             	lea    edx,[rax-0x2]
  905af7:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  905afa:	89 c1                	mov    ecx,eax
  905afc:	48 8b 9d c8 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x138]
  905b03:	48 63 d2             	movsxd rdx,edx
  905b06:	48 89 d0             	mov    rax,rdx
  905b09:	48 01 c0             	add    rax,rax
  905b0c:	48 01 d0             	add    rax,rdx
  905b0f:	48 c1 e0 04          	shl    rax,0x4
  905b13:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  905b17:	48 83 c0 18          	add    rax,0x18
  905b1b:	66 89 48 08          	mov    WORD PTR [rax+0x8],cx
  905b1f:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  905b23:	48 89 c7             	mov    rdi,rax
  905b26:	e8 1b 50 bb ff       	call   4bab46
  905b2b:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  905b2e:	48 83 c2 48          	add    rdx,0x48
  905b32:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  905b35:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  905b39:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  905b3c:	41 b9 01 00 00 00    	mov    r9d,0x1
  905b42:	49 89 d0             	mov    r8,rdx
  905b45:	b9 00 00 00 00       	mov    ecx,0x0
  905b4a:	48 8d 15 02 74 b3 00 	lea    rdx,[rip+0xb37402]        # 143cf53
  905b51:	48 89 c7             	mov    rdi,rax
  905b54:	ff d3                	call   rbx
  905b56:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  905b59:	8d 50 fe             	lea    edx,[rax-0x2]
  905b5c:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  905b5f:	89 c1                	mov    ecx,eax
  905b61:	48 8b 9d c8 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x138]
  905b68:	48 63 d2             	movsxd rdx,edx
  905b6b:	48 89 d0             	mov    rax,rdx
  905b6e:	48 01 c0             	add    rax,rax
  905b71:	48 01 d0             	add    rax,rdx
  905b74:	48 c1 e0 04          	shl    rax,0x4
  905b78:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  905b7c:	48 83 c0 1a          	add    rax,0x1a
  905b80:	66 89 48 08          	mov    WORD PTR [rax+0x8],cx
  905b84:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  905b88:	48 89 c7             	mov    rdi,rax
  905b8b:	e8 b6 4f bb ff       	call   4bab46
  905b90:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  905b93:	48 83 c2 48          	add    rdx,0x48
  905b97:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  905b9a:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  905b9e:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  905ba1:	41 b9 01 00 00 00    	mov    r9d,0x1
  905ba7:	49 89 d0             	mov    r8,rdx
  905baa:	b9 00 00 00 00       	mov    ecx,0x0
  905baf:	48 8d 15 a9 73 b3 00 	lea    rdx,[rip+0xb373a9]        # 143cf5f
  905bb6:	48 89 c7             	mov    rdi,rax
  905bb9:	ff d3                	call   rbx
  905bbb:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  905bbe:	8d 50 fe             	lea    edx,[rax-0x2]
  905bc1:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  905bc4:	89 c1                	mov    ecx,eax
  905bc6:	48 8b 9d c8 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x138]
  905bcd:	48 63 d2             	movsxd rdx,edx
  905bd0:	48 89 d0             	mov    rax,rdx
  905bd3:	48 01 c0             	add    rax,rax
  905bd6:	48 01 d0             	add    rax,rdx
  905bd9:	48 c1 e0 04          	shl    rax,0x4
  905bdd:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  905be1:	48 83 c0 1c          	add    rax,0x1c
  905be5:	66 89 48 08          	mov    WORD PTR [rax+0x8],cx
  905be9:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  905bed:	48 89 c7             	mov    rdi,rax
  905bf0:	e8 51 4f bb ff       	call   4bab46
  905bf5:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  905bf8:	48 83 c2 48          	add    rdx,0x48
  905bfc:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  905bff:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  905c03:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  905c06:	41 b9 01 00 00 00    	mov    r9d,0x1
  905c0c:	49 89 d0             	mov    r8,rdx
  905c0f:	b9 00 00 00 00       	mov    ecx,0x0
  905c14:	48 8d 15 4d 73 b3 00 	lea    rdx,[rip+0xb3734d]        # 143cf68
  905c1b:	48 89 c7             	mov    rdi,rax
  905c1e:	ff d3                	call   rbx
  905c20:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  905c23:	8d 50 fe             	lea    edx,[rax-0x2]
  905c26:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  905c29:	89 c1                	mov    ecx,eax
  905c2b:	48 8b 9d c8 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x138]
  905c32:	48 63 d2             	movsxd rdx,edx
  905c35:	48 89 d0             	mov    rax,rdx
  905c38:	48 01 c0             	add    rax,rax
  905c3b:	48 01 d0             	add    rax,rdx
  905c3e:	48 c1 e0 04          	shl    rax,0x4
  905c42:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  905c46:	48 83 c0 1e          	add    rax,0x1e
  905c4a:	66 89 48 08          	mov    WORD PTR [rax+0x8],cx
  905c4e:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  905c52:	48 89 c7             	mov    rdi,rax
  905c55:	e8 ec 4e bb ff       	call   4bab46
  905c5a:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  905c5d:	48 83 c2 48          	add    rdx,0x48
  905c61:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  905c64:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  905c68:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  905c6b:	41 b9 01 00 00 00    	mov    r9d,0x1
  905c71:	49 89 d0             	mov    r8,rdx
  905c74:	b9 00 00 00 00       	mov    ecx,0x0
  905c79:	48 8d 15 f4 72 b3 00 	lea    rdx,[rip+0xb372f4]        # 143cf74
  905c80:	48 89 c7             	mov    rdi,rax
  905c83:	ff d3                	call   rbx
  905c85:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  905c88:	8d 50 fe             	lea    edx,[rax-0x2]
  905c8b:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  905c8e:	89 c1                	mov    ecx,eax
  905c90:	48 8b 9d c8 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x138]
  905c97:	48 63 d2             	movsxd rdx,edx
  905c9a:	48 89 d0             	mov    rax,rdx
  905c9d:	48 01 c0             	add    rax,rax
  905ca0:	48 01 d0             	add    rax,rdx
  905ca3:	48 c1 e0 04          	shl    rax,0x4
  905ca7:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  905cab:	48 83 c0 20          	add    rax,0x20
  905caf:	66 89 48 08          	mov    WORD PTR [rax+0x8],cx
  905cb3:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  905cb7:	48 89 c7             	mov    rdi,rax
  905cba:	e8 87 4e bb ff       	call   4bab46
  905cbf:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  905cc2:	48 83 c2 48          	add    rdx,0x48
  905cc6:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  905cc9:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  905ccd:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  905cd0:	41 b9 01 00 00 00    	mov    r9d,0x1
  905cd6:	49 89 d0             	mov    r8,rdx
  905cd9:	b9 00 00 00 00       	mov    ecx,0x0
  905cde:	48 8d 15 9d 72 b3 00 	lea    rdx,[rip+0xb3729d]        # 143cf82
  905ce5:	48 89 c7             	mov    rdi,rax
  905ce8:	ff d3                	call   rbx
  905cea:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  905ced:	8d 50 fe             	lea    edx,[rax-0x2]
  905cf0:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  905cf3:	89 c1                	mov    ecx,eax
  905cf5:	48 8b 9d c8 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x138]
  905cfc:	48 63 d2             	movsxd rdx,edx
  905cff:	48 89 d0             	mov    rax,rdx
  905d02:	48 01 c0             	add    rax,rax
  905d05:	48 01 d0             	add    rax,rdx
  905d08:	48 c1 e0 04          	shl    rax,0x4
  905d0c:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  905d10:	48 83 c0 22          	add    rax,0x22
  905d14:	66 89 48 08          	mov    WORD PTR [rax+0x8],cx
  905d18:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  905d1c:	48 89 c7             	mov    rdi,rax
  905d1f:	e8 22 4e bb ff       	call   4bab46
  905d24:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  905d27:	48 83 c2 48          	add    rdx,0x48
  905d2b:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  905d2e:	48 8d 55 dc          	lea    rdx,[rbp-0x24]
  905d32:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  905d35:	41 b9 01 00 00 00    	mov    r9d,0x1
  905d3b:	49 89 d0             	mov    r8,rdx
  905d3e:	b9 00 00 00 00       	mov    ecx,0x0
  905d43:	48 8d 15 42 72 b3 00 	lea    rdx,[rip+0xb37242]        # 143cf8c
  905d4a:	48 89 c7             	mov    rdi,rax
  905d4d:	ff d3                	call   rbx
  905d4f:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  905d52:	8d 50 fe             	lea    edx,[rax-0x2]
  905d55:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  905d58:	89 c1                	mov    ecx,eax
  905d5a:	48 8b 9d c8 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x138]
  905d61:	48 63 d2             	movsxd rdx,edx
  905d64:	48 89 d0             	mov    rax,rdx
  905d67:	48 01 c0             	add    rax,rax
  905d6a:	48 01 d0             	add    rax,rdx
  905d6d:	48 c1 e0 04          	shl    rax,0x4
  905d71:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  905d75:	48 83 c0 24          	add    rax,0x24
  905d79:	66 89 48 08          	mov    WORD PTR [rax+0x8],cx
  905d7d:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  905d81:	48 89 c7             	mov    rdi,rax
  905d84:	e8 bd 4d bb ff       	call   4bab46
  905d89:	48 8b 10             	mov    rdx,QWORD PTR [rax]
  905d8c:	48 83 c2 30          	add    rdx,0x30
  905d90:	48 8b 1a             	mov    rbx,QWORD PTR [rdx]
  905d93:	48 8d 95 d0 fe ff ff 	lea    rdx,[rbp-0x130]
  905d9a:	8b 75 ec             	mov    esi,DWORD PTR [rbp-0x14]
  905d9d:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  905da4:	41 b9 04 01 00 00    	mov    r9d,0x104
  905daa:	49 89 d0             	mov    r8,rdx
  905dad:	48 8d 0d eb 71 b3 00 	lea    rcx,[rip+0xb371eb]        # 143cf9f
  905db4:	48 8d 15 e5 71 b3 00 	lea    rdx,[rip+0xb371e5]        # 143cfa0
  905dbb:	48 89 c7             	mov    rdi,rax
  905dbe:	ff d3                	call   rbx
  905dc0:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  905dc3:	44 8d 60 fe          	lea    r12d,[rax-0x2]
  905dc7:	48 8d 85 d0 fe ff ff 	lea    rax,[rbp-0x130]
  905dce:	48 89 c7             	mov    rdi,rax
  905dd1:	e8 a0 0e cf ff       	call   5f6c76
  905dd6:	48 89 c1             	mov    rcx,rax
  905dd9:	48 8b 9d c8 fe ff ff 	mov    rbx,QWORD PTR [rbp-0x138]
  905de0:	49 63 d4             	movsxd rdx,r12d
  905de3:	48 89 d0             	mov    rax,rdx
  905de6:	48 01 c0             	add    rax,rax
  905de9:	48 01 d0             	add    rax,rdx
  905dec:	48 c1 e0 04          	shl    rax,0x4
  905df0:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  905df4:	48 83 c0 30          	add    rax,0x30
  905df8:	48 89 08             	mov    QWORD PTR [rax],rcx
  905dfb:	83 45 ec 01          	add    DWORD PTR [rbp-0x14],0x1
  905dff:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  905e02:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  905e05:	0f 9e c0             	setle  al
  905e08:	84 c0                	test   al,al
  905e0a:	0f 85 02 f8 ff ff    	jne    905612
  905e10:	eb 1f                	jmp    905e31
  905e12:	89 d3                	mov    ebx,edx
  905e14:	49 89 c4             	mov    r12,rax
  905e17:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  905e1b:	48 89 c7             	mov    rdi,rax
  905e1e:	e8 f1 4c bb ff       	call   4bab14
  905e23:	4c 89 e0             	mov    rax,r12
  905e26:	48 63 d3             	movsxd rdx,ebx
  905e29:	48 89 c7             	mov    rdi,rax
  905e2c:	e8 f7 59 b4 ff       	call   44b828
  905e31:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  905e35:	48 89 c7             	mov    rdi,rax
  905e38:	e8 d7 4c bb ff       	call   4bab14
  905e3d:	48 81 c4 40 01 00 00 	add    rsp,0x140
  905e44:	5b                   	pop    rbx
  905e45:	41 5c                	pop    r12
  905e47:	c9                   	leave
  905e48:	c3                   	ret
